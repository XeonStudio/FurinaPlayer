using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using ATL;
using FurinaPlayer.Core.Helpers;
using FurinaPlayer.Core.Models;

namespace FurinaPlayer.Core.Services;

public class MetadataService
{
	private static readonly string[] SharedFolderCoverNames =
	{
		"cover.jpg", "cover.png", "folder.jpg", "folder.png",
		"front.jpg", "front.png", "album.jpg", "album.png",
		"Cover.jpg", "Folder.jpg", "Front.jpg"
	};

	private readonly ConcurrentDictionary<string, string> _savedCoverHashCache = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// 单次打开 ATL.Track 同时读取曲目元数据与封面缓存路径，避免导入大曲库时重复打开音频文件及重复扫描同目录封面。
	/// </summary>
	public (FurinaPlayer.Core.Models.Track Track, string? CoverPath) ReadTrackWithCover(
		string filePath,
		string cacheDir,
		ConcurrentDictionary<string, string?>? sharedFolderCoverCache = null,
		long? knownFileSize = null)
	{
		FurinaPlayer.Core.Models.Track track = new FurinaPlayer.Core.Models.Track
		{
			FilePath = filePath,
			Format = AudioFormatDetector.Detect(filePath)
		};
		if (knownFileSize.HasValue)
		{
			track.FileSize = knownFileSize.Value;
		}
		else
		{
			FileInfo fileInfo = new FileInfo(filePath);
			track.FileSize = fileInfo.Exists ? fileInfo.Length : 0;
		}

		byte[]? embeddedPic = null;
		try
		{
			ATL.Track atl = new ATL.Track(filePath);
			PopulateTrackFromAtl(track, atl);
			embeddedPic = ExtractEmbeddedCoverBytes(atl);
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(track.Title))
		{
			track.Title = Path.GetFileNameWithoutExtension(filePath);
		}

		string? coverPath = null;
		if (embeddedPic != null && embeddedPic.Length > 0)
		{
			coverPath = SaveCoverBytesToCache(embeddedPic, cacheDir);
		}
		else
		{
			// First check track-specific sidecar image ([basename].jpg / .png), then shared folder cover cached per directory
			byte[]? trackSidecar = ReadTrackSidecarCoverBytes(filePath);
			if (trackSidecar != null && trackSidecar.Length > 0)
			{
				coverPath = SaveCoverBytesToCache(trackSidecar, cacheDir);
			}
			else
			{
				string? dir = Path.GetDirectoryName(filePath);
				if (!string.IsNullOrEmpty(dir))
				{
					coverPath = sharedFolderCoverCache != null
						? sharedFolderCoverCache.GetOrAdd(dir, d => FindAndCacheSharedFolderCover(d, cacheDir))
						: FindAndCacheSharedFolderCover(dir, cacheDir);
				}
			}
		}

		track.CoverPath = coverPath;
		return (track, coverPath);
	}

	public FurinaPlayer.Core.Models.Track ReadTrack(string filePath)
	{
		FurinaPlayer.Core.Models.Track track = new FurinaPlayer.Core.Models.Track
		{
			FilePath = filePath,
			Format = AudioFormatDetector.Detect(filePath)
		};
		FileInfo fileInfo = new FileInfo(filePath);
		track.FileSize = (fileInfo.Exists ? fileInfo.Length : 0);
		try
		{
			ATL.Track track2 = new ATL.Track(filePath);
			PopulateTrackFromAtl(track, track2);
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(track.Title))
		{
			track.Title = Path.GetFileNameWithoutExtension(filePath);
		}
		return track;
	}

	private static void PopulateTrackFromAtl(FurinaPlayer.Core.Models.Track track, ATL.Track atl)
	{
		track.Title = Safe(atl.Title);
		track.Artist = Safe(atl.Artist);
		track.Album = Safe(atl.Album);
		track.AlbumArtist = Safe(atl.AlbumArtist);
		track.Genre = Safe(atl.Genre);
		track.Year = atl.Year.GetValueOrDefault();
		track.TrackNumber = atl.TrackNumber.GetValueOrDefault();
		track.DiscNumber = atl.DiscNumber.GetValueOrDefault();
		track.DurationMilliseconds = (long)atl.DurationMs;
		track.SampleRate = (int)atl.SampleRate;
		track.BitDepth = (atl.BitDepth > 0) ? atl.BitDepth : 0;
		track.Bitrate = atl.Bitrate;
		track.EmbeddedLyrics = string.IsNullOrWhiteSpace(atl.Lyrics?.UnsynchronizedLyrics) ? null : atl.Lyrics.UnsynchronizedLyrics;
	}

	private static byte[]? ExtractEmbeddedCoverBytes(ATL.Track track)
	{
		var pictures = track.EmbeddedPictures;
		if (pictures == null || pictures.Count == 0) return null;
		PictureInfo? pictureInfo = pictures.FirstOrDefault((PictureInfo p) =>
			p.PicType == PictureInfo.PIC_TYPE.Generic || p.PicType == PictureInfo.PIC_TYPE.Front || p.PicType == PictureInfo.PIC_TYPE.Back);
		pictureInfo ??= pictures.FirstOrDefault();
		return pictureInfo?.PictureData;
	}

	public byte[]? ExtractCover(string filePath)
	{
		try
		{
			ATL.Track track = new ATL.Track(filePath);
			return ExtractEmbeddedCoverBytes(track);
		}
		catch
		{
			return null;
		}
	}

	public string? ExtractCoverToFile(string filePath, string cacheDir)
	{
		byte[]? array = ExtractCover(filePath);
		if (array == null || array.Length == 0)
		{
			// Check if folder contains cover images (cover.jpg, folder.jpg, front.jpg, [trackname].jpg, etc.)
			array = FindFolderCoverBytes(filePath);
		}
		if (array == null || array.Length == 0)
		{
			return null;
		}
		return SaveCoverBytesToCache(array, cacheDir);
	}

	public void ClearCoverCache() => _savedCoverHashCache.Clear();

	private string? SaveCoverBytesToCache(byte[] array, string cacheDir)
	{
		try
		{
			string ext = DetectImageExtension(array);
			string hashHex = Convert.ToHexString(SHA1.HashData(array)).ToLowerInvariant().Substring(0, 16);
			string cacheKey = $"{cacheDir}|{hashHex}";
			if (_savedCoverHashCache.TryGetValue(cacheKey, out string? cachedPath))
			{
				if (File.Exists(cachedPath))
				{
					return cachedPath;
				}
				_savedCoverHashCache.TryRemove(cacheKey, out _);
			}
			Directory.CreateDirectory(cacheDir);
			string targetPath = Path.Combine(cacheDir, "cover_" + hashHex + ext);
			if (!File.Exists(targetPath))
			{
				string tmpPath = targetPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
				try
				{
					File.WriteAllBytes(tmpPath, array);
					File.Move(tmpPath, targetPath, overwrite: false);
				}
				catch (IOException) when (File.Exists(targetPath))
				{
				}
				finally
				{
					try
					{
						if (File.Exists(tmpPath))
						{
							File.Delete(tmpPath);
						}
					}
					catch
					{
					}
				}
			}
			_savedCoverHashCache[cacheKey] = targetPath;
			return targetPath;
		}
		catch
		{
			return null;
		}
	}

	private static byte[]? ReadTrackSidecarCoverBytes(string filePath)
	{
		try
		{
			string sameBaseJpg = Path.ChangeExtension(filePath, ".jpg");
			if (File.Exists(sameBaseJpg)) return File.ReadAllBytes(sameBaseJpg);
			string sameBasePng = Path.ChangeExtension(filePath, ".png");
			if (File.Exists(sameBasePng)) return File.ReadAllBytes(sameBasePng);
		}
		catch
		{
		}
		return null;
	}

	private string? FindAndCacheSharedFolderCover(string dir, string cacheDir)
	{
		try
		{
			if (!Directory.Exists(dir)) return null;
			foreach (string name in SharedFolderCoverNames)
			{
				string p = Path.Combine(dir, name);
				if (File.Exists(p))
				{
					return SaveCoverBytesToCache(File.ReadAllBytes(p), cacheDir);
				}
			}
			foreach (string f in Directory.EnumerateFiles(dir, "*.*"))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext == ".jpg" || ext == ".png" || ext == ".jpeg" || ext == ".webp")
				{
					return SaveCoverBytesToCache(File.ReadAllBytes(f), cacheDir);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static byte[]? FindFolderCoverBytes(string filePath)
	{
		byte[]? sidecar = ReadTrackSidecarCoverBytes(filePath);
		if (sidecar != null) return sidecar;

		try
		{
			string? dir = Path.GetDirectoryName(filePath);
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return null;

			foreach (var name in SharedFolderCoverNames)
			{
				string p = Path.Combine(dir, name);
				if (File.Exists(p))
				{
					return File.ReadAllBytes(p);
				}
			}

			foreach (var f in Directory.EnumerateFiles(dir, "*.*"))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext == ".jpg" || ext == ".png" || ext == ".jpeg" || ext == ".webp")
				{
					return File.ReadAllBytes(f);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string DetectImageExtension(byte[] bytes)
	{
		if (bytes.Length > 3 && bytes[0] == byte.MaxValue && bytes[1] == 216 && bytes[2] == byte.MaxValue)
		{
			return ".jpg";
		}
		if (bytes.Length > 8 && bytes[0] == 137 && bytes[1] == 80 && bytes[2] == 78 && bytes[3] == 71)
		{
			return ".png";
		}
		if (bytes.Length > 2 && bytes[0] == 66 && bytes[1] == 77)
		{
			return ".bmp";
		}
		return ".jpg";
	}

	private static string Safe(string? s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return s.Trim();
		}
		return string.Empty;
	}

	public static (string Title, string Artist, string Album, int TrackNumber, int Year, string Genre, bool HasArt) ReadBasicTags(string filePath)
	{
		try
		{
			ATL.Track atl = new ATL.Track(filePath);
			return (
				string.IsNullOrWhiteSpace(atl.Title) ? Path.GetFileNameWithoutExtension(filePath) : atl.Title,
				atl.Artist ?? string.Empty,
				atl.Album ?? string.Empty,
				atl.TrackNumber ?? 0,
				atl.Year ?? 0,
				atl.Genre ?? string.Empty,
				atl.EmbeddedPictures?.Count > 0);
		}
		catch
		{
			return (Path.GetFileNameWithoutExtension(filePath), string.Empty, string.Empty, 0, 0, string.Empty, false);
		}
	}

	public static bool WriteBasicTags(string filePath, string? title, string? artist, string? album, int? trackNumber, int? year, string? genre)
	{
		try
		{
			ATL.Track atl = new ATL.Track(filePath);
			if (title != null) atl.Title = title;
			if (artist != null) atl.Artist = artist;
			if (album != null) atl.Album = album;
			if (trackNumber.HasValue) atl.TrackNumber = trackNumber.Value;
			if (year.HasValue) atl.Year = year.Value;
			if (genre != null) atl.Genre = genre;
			return atl.Save();
		}
		catch
		{
			return false;
		}
	}
}
