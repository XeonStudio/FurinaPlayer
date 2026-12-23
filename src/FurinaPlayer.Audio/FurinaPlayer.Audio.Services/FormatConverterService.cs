using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ATL;
using FurinaPlayer.Audio.Decoders;
using FurinaPlayer.Core.Services;
using LibVLCSharp.Shared;
using NAudio.MediaFoundation;
using NAudio.Wave;

namespace FurinaPlayer.Audio.Services;

public enum ConvertTargetFormat
{
	AutoMp3OrFlac = 0,
	Mp3 = 1,
	Flac = 2
}

public sealed class ConvertRequest
{
	public required string InputPath { get; init; }
	public string? OutputDirectory { get; init; }
	public ConvertTargetFormat TargetFormat { get; init; } = ConvertTargetFormat.AutoMp3OrFlac;
	public bool AutoEnrichMetadata { get; init; } = true;
	public bool EnableOnlineEnrich { get; init; } = true;
	public string? EKey { get; init; }
	public string? EKeyDbPath { get; init; }
}

public sealed record ConvertProgressInfo(int Percent, string Stage);

public sealed class ConvertResult
{
	public bool Success { get; init; }
	public string? ErrorMessage { get; init; }
	public string? OutputPath { get; init; }
	public string SourceFormat { get; init; } = string.Empty;
	public string DecryptedContainer { get; init; } = string.Empty;
	public string TargetContainer { get; init; } = string.Empty;

	public string Title { get; init; } = string.Empty;
	public string Artist { get; init; } = string.Empty;
	public string Album { get; init; } = string.Empty;

	public bool HasMetadata { get; init; }
	public bool MetadataCompleted { get; init; }
	public bool HasLyrics { get; init; }
	public bool LyricsCompleted { get; init; }
	public bool HasCover { get; init; }
	public bool CoverCompleted { get; init; }
}

/// <summary>
/// 加密音频解密、MP3/FLAC 转码与元数据/内嵌歌词/专辑封面完整性检查与补齐服务
/// </summary>
public sealed class FormatConverterService
{
	private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
	private static LibVLC? _transcodeVlc;
	private static readonly object _vlcLock = new();
	private static readonly SemaphoreSlim _transcodeLock = new(1, 1);
	private static readonly object _outputPathLock = new();

	private readonly StreamingService _streamingService;
	private readonly LyricService _lyricService;

	public FormatConverterService(StreamingService? streamingService = null, LyricService? lyricService = null)
	{
		_streamingService = streamingService ?? new StreamingService();
		_lyricService = lyricService ?? new LyricService();
	}

	public async Task<ConvertResult> ConvertFileAsync(
		ConvertRequest request,
		IProgress<ConvertProgressInfo>? progress = null,
		CancellationToken ct = default)
	{
		string? tempInput = null;
		string? tempWav = null;
		string? reservedOutputPath = null;
		bool conversionSucceeded = false;
		try
		{
			ct.ThrowIfCancellationRequested();
			progress?.Report(new ConvertProgressInfo(10, Loc.T("正在解密私有音频容器...")));

			bool isNcm = string.Equals(Path.GetExtension(request.InputPath), ".ncm", StringComparison.OrdinalIgnoreCase);
			string baseName = Path.GetFileNameWithoutExtension(request.InputPath);
			string outputDir = !string.IsNullOrWhiteSpace(request.OutputDirectory)
				? request.OutputDirectory
				: (Path.GetDirectoryName(request.InputPath) ?? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));

			DecodedHeaderInfo header;
			string outputPath = string.Empty;
			string targetExt = string.Empty;
			string srcContainer = string.Empty;
			bool directStreamedToOutput = false;

			if (isNcm)
			{
				header = await Task.Run(() => AudioDecoders.DecodeNcmToFile(request.InputPath, hdr =>
				{
					srcContainer = hdr.Container.ToLowerInvariant();
					if (srcContainer == "bin")
					{
						throw new InvalidDataException(Loc.T("解密后的音频流格式无法识别，请确认原文件未损坏"));
					}

					targetExt = request.TargetFormat switch
					{
						ConvertTargetFormat.Mp3 => "mp3",
						ConvertTargetFormat.Flac => "flac",
						_ => srcContainer == "mp3" ? "mp3" : "flac"
					};

					Directory.CreateDirectory(outputDir);
					outputPath = ReserveUniqueOutputPath(outputDir, baseName, targetExt);
					reservedOutputPath = outputPath;

					if (string.Equals(srcContainer, targetExt, StringComparison.OrdinalIgnoreCase))
					{
						directStreamedToOutput = true;
						return outputPath;
					}

					string tempDir = Path.Combine(Path.GetTempPath(), "FurinaPlayer_Convert");
					Directory.CreateDirectory(tempDir);
					tempInput = Path.Combine(tempDir, $"{Guid.NewGuid():N}.{srcContainer}");
					return tempInput;
				}, ct), ct).ConfigureAwait(false);
			}
			else
			{
				DecodedAudioResult decoded = await Task.Run(() =>
					AudioDecoders.DecodeFile(request.InputPath, new AudioDecodeOptions
					{
						EKey = request.EKey,
						EKeyDbPath = request.EKeyDbPath
					}), ct).ConfigureAwait(false);

				srcContainer = decoded.Container.ToLowerInvariant();
				if (srcContainer == "bin")
				{
					return new ConvertResult
					{
						Success = false,
						SourceFormat = decoded.SourceFormat,
						ErrorMessage = Loc.T("解密后的音频流格式无法识别，请确认原文件未损坏")
					};
				}

				targetExt = request.TargetFormat switch
				{
					ConvertTargetFormat.Mp3 => "mp3",
					ConvertTargetFormat.Flac => "flac",
					_ => srcContainer == "mp3" ? "mp3" : "flac"
				};

				Directory.CreateDirectory(outputDir);
				outputPath = ReserveUniqueOutputPath(outputDir, baseName, targetExt);
				reservedOutputPath = outputPath;
				header = new DecodedHeaderInfo
				{
					Container = srcContainer,
					SourceFormat = decoded.SourceFormat,
					Title = decoded.Title,
					Artist = decoded.Artist,
					Album = decoded.Album,
					CoverBytes = decoded.CoverBytes
				};

				ct.ThrowIfCancellationRequested();
				if (string.Equals(srcContainer, targetExt, StringComparison.OrdinalIgnoreCase))
				{
					progress?.Report(new ConvertProgressInfo(55, Loc.T("原音质匹配，正在无损写出音频...")));
					await File.WriteAllBytesAsync(outputPath, decoded.AudioBytes, ct).ConfigureAwait(false);
					directStreamedToOutput = true;
				}
				else
				{
					string tempDir = Path.Combine(Path.GetTempPath(), "FurinaPlayer_Convert");
					Directory.CreateDirectory(tempDir);
					tempInput = Path.Combine(tempDir, $"{Guid.NewGuid():N}.{srcContainer}");
					await File.WriteAllBytesAsync(tempInput, decoded.AudioBytes, ct).ConfigureAwait(false);
				}
			}

			ct.ThrowIfCancellationRequested();

			if (!directStreamedToOutput)
			{
				progress?.Report(new ConvertProgressInfo(40, Loc.F("正在转码为 {0}...", targetExt.ToUpperInvariant())));
				string transcodeInput = tempInput ?? throw new InvalidOperationException("缺少临时转码输入文件");

				await _transcodeLock.WaitAsync(ct).ConfigureAwait(false);
				try
				{
					if (targetExt == "mp3")
					{
						string wavSource = transcodeInput;
						if (srcContainer != "wav")
						{
							bool ok = await Task.Run(() => LibVlcPcmTranscoder.TryDecodeToWav(transcodeInput, out tempWav), ct).ConfigureAwait(false);
							if (!ok || string.IsNullOrEmpty(tempWav))
							{
								throw new InvalidOperationException(Loc.F("无法将 {0} 解码为 PCM 进行 MP3 编码", srcContainer.ToUpperInvariant()));
							}
							wavSource = tempWav;
						}
						await Task.Run(() => EncodeWavToMp3(wavSource, outputPath), ct).ConfigureAwait(false);
					}
					else // flac
					{
						await Task.Run(() => TranscodeToFlacWithLibVlc(transcodeInput, outputPath, ct), ct).ConfigureAwait(false);
					}
				}
				finally
				{
					_transcodeLock.Release();
				}
			}

			ct.ThrowIfCancellationRequested();
			progress?.Report(new ConvertProgressInfo(75, Loc.T("正在检查并补齐元数据、内嵌歌词与封面...")));

			var enrich = await CheckAndEnrichTagsAsync(
				outputPath,
				baseName,
				header,
				request.AutoEnrichMetadata,
				request.EnableOnlineEnrich,
				ct).ConfigureAwait(false);

			progress?.Report(new ConvertProgressInfo(100, Loc.T("转换完成")));
			conversionSucceeded = true;

			return new ConvertResult
			{
				Success = true,
				OutputPath = outputPath,
				SourceFormat = header.SourceFormat,
				DecryptedContainer = srcContainer,
				TargetContainer = targetExt,
				Title = enrich.Title,
				Artist = enrich.Artist,
				Album = enrich.Album,
				HasMetadata = enrich.HasMetadata,
				MetadataCompleted = enrich.MetadataCompleted,
				HasLyrics = enrich.HasLyrics,
				LyricsCompleted = enrich.LyricsCompleted,
				HasCover = enrich.HasCover,
				CoverCompleted = enrich.CoverCompleted
			};
		}
		catch (InvalidDataException ex)
		{
			return new ConvertResult
			{
				Success = false,
				ErrorMessage = ex.Message
			};
		}
		catch (OperationCanceledException)
		{
			return new ConvertResult
			{
				Success = false,
				ErrorMessage = Loc.T("任务已取消")
			};
		}
		catch (Exception ex)
		{
			return new ConvertResult
			{
				Success = false,
				ErrorMessage = ex.Message
			};
		}
		finally
		{
			if (!conversionSucceeded)
			{
				TryDeleteFile(reservedOutputPath);
			}
			TryDeleteFile(tempInput);
			TryDeleteFile(tempWav);
		}
	}

	private static string ReserveUniqueOutputPath(string dir, string baseName, string ext)
	{
		lock (_outputPathLock)
		{
			string candidate = Path.Combine(dir, $"{baseName}.{ext}");
			if (!File.Exists(candidate))
			{
				using (File.Create(candidate)) { }
				return candidate;
			}
			for (int i = 1; i < 1000; i++)
			{
				string alt = Path.Combine(dir, $"{baseName} ({i}).{ext}");
				if (!File.Exists(alt))
				{
					using (File.Create(alt)) { }
					return alt;
				}
			}
			string guidPath = Path.Combine(dir, $"{baseName}_{Guid.NewGuid():N}.{ext}");
			using (File.Create(guidPath)) { }
			return guidPath;
		}
	}

	private static void EncodeWavToMp3(string wavPath, string outputMp3Path)
	{
		MediaFoundationApi.Startup();
		using var reader = new AudioFileReader(wavPath);
		MediaFoundationEncoder.EncodeToMp3(reader, outputMp3Path, 320000);
	}

	private static void TranscodeToFlacWithLibVlc(string inputPath, string outputFlacPath, CancellationToken ct)
	{
		LibVLC vlc = GetOrCreateTranscodeVlc();
		using var media = new Media(vlc, new Uri(inputPath));
		string escapedDst = outputFlacPath.Replace("\\", "\\\\").Replace("\"", "\\\"");
		media.AddOption($":sout=#transcode{{acodec=flac,channels=2}}:std{{access=file,mux=raw,dst=\"{escapedDst}\"}}");
		media.AddOption(":sout-keep");

		using var done = new ManualResetEventSlim(false);
		bool failed = false;

		EventHandler<EventArgs> onEndReached = (_, _) => done.Set();
		EventHandler<EventArgs> onEncounteredError = (_, _) =>
		{
			failed = true;
			done.Set();
		};
		EventHandler<EventArgs> onStopped = (_, _) => done.Set();

		var mp = new MediaPlayer(media);
		try
		{
			mp.EndReached += onEndReached;
			mp.EncounteredError += onEncounteredError;
			mp.Stopped += onStopped;

			if (!mp.Play())
				throw new InvalidOperationException("LibVLC 无法启动 FLAC 转码管线");

			while (!done.Wait(150))
			{
				ct.ThrowIfCancellationRequested();
			}
		}
		finally
		{
			mp.EndReached -= onEndReached;
			mp.EncounteredError -= onEncounteredError;
			mp.Stopped -= onStopped;
			try { mp.Stop(); } catch { }
			try { mp.Dispose(); } catch { }
		}

		if (failed || !File.Exists(outputFlacPath) || new FileInfo(outputFlacPath).Length == 0)
			throw new InvalidOperationException("LibVLC FLAC 转码失败");
	}

	private static LibVLC GetOrCreateTranscodeVlc()
	{
		lock (_vlcLock)
		{
			if (_transcodeVlc != null) return _transcodeVlc;
			string baseDir = AppContext.BaseDirectory;
			string libvlcDir = Path.Combine(baseDir, "libvlc", "win-x64");
			if (Directory.Exists(libvlcDir))
			{
				LibVLCSharp.Shared.Core.Initialize(libvlcDir);
			}
			else
			{
				LibVLCSharp.Shared.Core.Initialize();
			}
			_transcodeVlc = new LibVLC("--no-video", "--quiet");
			return _transcodeVlc;
		}
	}

	private sealed record EnrichOutcome(
		string Title,
		string Artist,
		string Album,
		bool HasMetadata,
		bool MetadataCompleted,
		bool HasLyrics,
		bool LyricsCompleted,
		bool HasCover,
		bool CoverCompleted);

	private async Task<EnrichOutcome> CheckAndEnrichTagsAsync(
		string outputPath,
		string fileBaseName,
		DecodedHeaderInfo decoded,
		bool autoEnrich,
		bool enableOnline,
		CancellationToken ct)
	{
		var localPrep = await Task.Run(() =>
		{
			var track = new ATL.Track(outputPath);
			bool modified = false;
			bool metaCompleted = false;
			bool coverCompleted = false;

			bool titleMissing = string.IsNullOrWhiteSpace(track.Title) || string.Equals(track.Title.Trim(), fileBaseName.Trim(), StringComparison.OrdinalIgnoreCase);

			if (titleMissing && !string.IsNullOrWhiteSpace(decoded.Title))
			{
				track.Title = decoded.Title;
				titleMissing = false;
				modified = true;
				metaCompleted = true;
			}
			if (string.IsNullOrWhiteSpace(track.Artist) && !string.IsNullOrWhiteSpace(decoded.Artist))
			{
				track.Artist = decoded.Artist;
				modified = true;
				metaCompleted = true;
			}
			if (string.IsNullOrWhiteSpace(track.Album) && !string.IsNullOrWhiteSpace(decoded.Album))
			{
				track.Album = decoded.Album;
				modified = true;
				metaCompleted = true;
			}
			if (track.EmbeddedPictures.Count == 0 && decoded.CoverBytes is { Length: > 64 })
			{
				track.EmbeddedPictures.Add(PictureInfo.fromBinaryData(decoded.CoverBytes, PictureInfo.PIC_TYPE.Front));
				modified = true;
				coverCompleted = true;
			}

			var (parsedArtist, parsedTitle) = ParseArtistAndTitleFromFileName(fileBaseName);
			if (titleMissing && !string.IsNullOrWhiteSpace(parsedTitle))
			{
				track.Title = parsedTitle;
				titleMissing = false;
				modified = true;
				metaCompleted = true;
			}
			if (string.IsNullOrWhiteSpace(track.Artist) && !string.IsNullOrWhiteSpace(parsedArtist))
			{
				track.Artist = parsedArtist;
				modified = true;
				metaCompleted = true;
			}

			bool hasLyricsNow = HasEmbeddedLyrics(track);
			bool hasCoverNow = track.EmbeddedPictures.Count > 0;
			bool hasFullMetaNow = !string.IsNullOrWhiteSpace(track.Title) && !string.IsNullOrWhiteSpace(track.Artist) && !string.IsNullOrWhiteSpace(track.Album);

			return (track, modified, metaCompleted, coverCompleted, titleMissing, hasLyricsNow, hasCoverNow, hasFullMetaNow, parsedTitle, parsedArtist);
		}, ct).ConfigureAwait(false);

		var track = localPrep.track;
		bool modified = localPrep.modified;
		bool metaCompleted = localPrep.metaCompleted;
		bool lyricsCompleted = false;
		bool coverCompleted = localPrep.coverCompleted;
		bool titleMissing = localPrep.titleMissing;

		// 3. 在线完整性补齐（元数据 / 内嵌歌词 / 专辑封面）
		if (autoEnrich && enableOnline && (!localPrep.hasFullMetaNow || !localPrep.hasLyricsNow || !localPrep.hasCoverNow))
		{
			string qTitle = !string.IsNullOrWhiteSpace(track.Title) ? track.Title : localPrep.parsedTitle;
			string qArtist = !string.IsNullOrWhiteSpace(track.Artist) ? track.Artist : localPrep.parsedArtist;
			string searchQuery = string.IsNullOrWhiteSpace(qArtist) ? qTitle : $"{qTitle} {qArtist}";

			if (!string.IsNullOrWhiteSpace(searchQuery))
			{
				try
				{
					var results = await _streamingService.SearchOnlineTracksAsync(searchQuery, offset: 0, limit: 5, searchType: 1, platform: "网易云音乐")
						.WaitAsync(TimeSpan.FromSeconds(8), ct).ConfigureAwait(false);
					var best = results.FirstOrDefault();
					if (best != null)
					{
						if (titleMissing && !string.IsNullOrWhiteSpace(best.Title))
						{
							track.Title = best.Title;
							titleMissing = false;
							modified = true;
							metaCompleted = true;
						}
						if (string.IsNullOrWhiteSpace(track.Artist) && !string.IsNullOrWhiteSpace(best.Artist))
						{
							track.Artist = best.Artist;
							modified = true;
							metaCompleted = true;
						}
						if (string.IsNullOrWhiteSpace(track.Album) && !string.IsNullOrWhiteSpace(best.Album))
						{
							track.Album = best.Album;
							modified = true;
							metaCompleted = true;
						}

						if (track.EmbeddedPictures.Count == 0 && !string.IsNullOrWhiteSpace(best.CoverUrl))
						{
							try
							{
								byte[] coverData = await _http.GetByteArrayAsync(best.CoverUrl, ct).ConfigureAwait(false);
								if (coverData.Length > 128)
								{
									track.EmbeddedPictures.Add(PictureInfo.fromBinaryData(coverData, PictureInfo.PIC_TYPE.Front));
									modified = true;
									coverCompleted = true;
								}
							}
							catch { }
						}
					}
				}
				catch { }

				if (!localPrep.hasLyricsNow)
				{
					try
					{
						var lrcDoc = await _lyricService.SearchOnlineWithFallbackAsync(qTitle, qArtist, ct)
							.WaitAsync(TimeSpan.FromSeconds(8), ct).ConfigureAwait(false);
						if (lrcDoc != null && lrcDoc.Lines.Count > 0)
						{
							string lrcText = FormatLrcText(lrcDoc);
							if (!string.IsNullOrWhiteSpace(lrcText))
							{
								track.Lyrics.UnsynchronizedLyrics = lrcText;
								track.AdditionalFields["LYRICS"] = lrcText;
								modified = true;
								lyricsCompleted = true;
							}
						}
					}
					catch { }
				}
			}
		}

		if (modified)
		{
			await Task.Run(() => track.Save(), ct).ConfigureAwait(false);
		}

		bool finalMeta = !string.IsNullOrWhiteSpace(track.Title) && !string.IsNullOrWhiteSpace(track.Artist);
		bool finalLyrics = HasEmbeddedLyrics(track);
		bool finalCover = track.EmbeddedPictures.Count > 0;

		return new EnrichOutcome(
			track.Title ?? fileBaseName,
			track.Artist ?? string.Empty,
			track.Album ?? string.Empty,
			finalMeta,
			metaCompleted && finalMeta,
			finalLyrics,
			lyricsCompleted && finalLyrics,
			finalCover,
			coverCompleted && finalCover);
	}

	private static bool HasEmbeddedLyrics(ATL.Track track)
	{
		if (!string.IsNullOrWhiteSpace(track.Lyrics?.UnsynchronizedLyrics)) return true;
		if (track.Lyrics?.SynchronizedLyrics is { Count: > 0 }) return true;
		if (track.AdditionalFields != null && track.AdditionalFields.TryGetValue("LYRICS", out string? v) && !string.IsNullOrWhiteSpace(v))
			return true;
		return false;
	}

	private static string FormatLrcText(FurinaPlayer.Core.Models.LyricDocument doc)
	{
		var lines = new List<string>(doc.Lines.Count);
		foreach (var line in doc.Lines)
		{
			int totalMs = (int)Math.Max(0, line.Time.TotalMilliseconds);
			int min = totalMs / 60000;
			int sec = (totalMs % 60000) / 1000;
			int cs = (totalMs % 1000) / 10;
			lines.Add($"[{min:00}:{sec:00}.{cs:00}]{line.Text}");
		}
		return string.Join(Environment.NewLine, lines);
	}

	private static (string artist, string title) ParseArtistAndTitleFromFileName(string name)
	{
		int dash = name.IndexOf(" - ", StringComparison.Ordinal);
		if (dash > 0 && dash + 3 < name.Length)
		{
			return (name[..dash].Trim(), name[(dash + 3)..].Trim());
		}
		return (string.Empty, name.Trim());
	}

	private static void TryDeleteFile(string? path)
	{
		if (string.IsNullOrEmpty(path)) return;
		try { if (File.Exists(path)) File.Delete(path); } catch { }
	}
}
