using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FurinaPlayer.Core.Helpers;
using FurinaPlayer.Core.Models;

namespace FurinaPlayer.Core.Services;

public class LibraryService : IDisposable
{
	private readonly LibraryDbContext _db;

	private readonly MetadataService _metadata = new MetadataService();

	private readonly string _coverDir;

	private readonly SemaphoreSlim _dbGate = new SemaphoreSlim(1, 1);

	public string CoverDirectory => _coverDir;

	public LibraryDbContext Db => _db;

	public LibraryService(string dbPath)
	{
		_db = new LibraryDbContext(dbPath);
		_coverDir = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(dbPath)) ?? ".", "covers");
	}

	public async Task InitializeAsync()
	{
		try
		{
			SQLitePCL.Batteries_V2.Init();
		}
		catch
		{
		}
		await _db.Database.EnsureCreatedAsync();
		try
		{
			await _db.Database.ExecuteSqlRawAsync(
				"PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL; PRAGMA busy_timeout=5000; PRAGMA foreign_keys=ON; PRAGMA cache_size=-8192; PRAGMA temp_store=MEMORY;");
			await _db.Database.ExecuteSqlRawAsync(
				"CREATE INDEX IF NOT EXISTS IX_Tracks_Album_Disc_Track ON Tracks(Album, DiscNumber, TrackNumber);");
		}
		catch
		{
		}
	}

	private async Task RepairCoverPathsAsync()
	{
		try
		{
			List<Track> list = await _db.Tracks.ToListAsync();
			bool flag = false;
			foreach (Track item in list)
			{
				if (!string.IsNullOrEmpty(item.CoverPath) && File.Exists(item.CoverPath))
				{
					continue;
				}

				if (!string.IsNullOrEmpty(item.CoverPath))
				{
					string fileName = Path.GetFileName(item.CoverPath);
					if (!string.IsNullOrWhiteSpace(fileName))
					{
						string text = Path.Combine(_coverDir, fileName);
						if (File.Exists(text))
						{
							item.CoverPath = text;
							flag = true;
							continue;
						}
					}
				}

				// If CoverPath is missing or broken, try extracting from file / same folder
				if (!string.IsNullOrEmpty(item.FilePath) && File.Exists(item.FilePath))
				{
					string? extracted = _metadata.ExtractCoverToFile(item.FilePath, _coverDir);
					if (!string.IsNullOrEmpty(extracted) && File.Exists(extracted))
					{
						item.CoverPath = extracted;
						flag = true;
						continue;
					}
				}

				if (item.CoverPath != null)
				{
					item.CoverPath = null;
					flag = true;
				}
			}
			if (flag)
			{
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
		}
	}
	public static string NormalizePath(string path)
	{
		try
		{
			return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}
		catch
		{
			return path.Trim();
		}
	}

	private static string BuildFileSignature(string filePath, long fileSize)
	{
		return $"{Path.GetFileName(filePath).ToLowerInvariant()}|{fileSize}";
	}

	private static string? BuildContentSignature(string? title, string? artist, double durationMs)
	{
		if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(artist)) return null;
		string t = title.Trim().ToLowerInvariant();
		string a = artist.Trim().ToLowerInvariant();
		if (t == "未知曲目" || a == "未知艺术家") return null;
		long sec = (long)Math.Round(durationMs / 1000.0);
		return $"{t}|{a}|{sec}";
	}

	private async Task DeduplicateExistingTracksAsync()
	{
		try
		{
			List<Track> all = await _db.Tracks.OrderBy(t => t.Id).ToListAsync();
			if (all.Count <= 1) return;
			var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var seenContent = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var toRemove = new List<Track>();
			foreach (Track t in all)
			{
				string norm = NormalizePath(t.FilePath);
				if (!seenPaths.Add(norm))
				{
					toRemove.Add(t);
					continue;
				}
				string? sig = BuildContentSignature(t.Title, t.Artist, t.DurationMilliseconds);
				if (sig != null && !seenContent.Add(sig))
				{
					// Same song imported multiple times from different paths
					if (!File.Exists(t.FilePath) || seenPaths.Count > 0)
					{
						toRemove.Add(t);
					}
				}
			}
			if (toRemove.Count > 0)
			{
				_db.Tracks.RemoveRange(toRemove);
				await _db.SaveChangesAsync();
			}
		}
		catch { }
	}

	public async Task<(int Added, int Updated, int Failed)> ScanFolderAsync(string folder, IProgress<(string file, int total)>? progress = null, CancellationToken ct = default(CancellationToken))
	{
		if (!Directory.Exists(folder))
		{
			return (Added: 0, Updated: 0, Failed: 0);
		}
		var files = new FileSystemEnumerable<(string FullPath, long Length)>(
			folder,
			(ref FileSystemEntry entry) => (entry.ToFullPath(), entry.Length),
			new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true, ReturnSpecialDirectories = false })
		{
			ShouldIncludePredicate = (ref FileSystemEntry entry) =>
				!entry.IsDirectory && AudioFormatDetector.IsSupportedExtension(entry.FileName)
		}.ToList();

		var res = await ImportFilesWithSizesInternalAsync(files, progress, ct);
		return (Added: res.Added, Updated: res.Skipped, Failed: res.Failed);
	}

	public async Task<(int Added, int Skipped, int Failed)> ImportFilesBatchAsync(IEnumerable<string> filePaths, IProgress<(string file, int total)>? progress = null, CancellationToken ct = default(CancellationToken))
	{
		List<(string FullPath, long Length)> files = filePaths
			.Where(f => !string.IsNullOrWhiteSpace(f) && File.Exists(f) && AudioFormatDetector.IsSupportedExtension(f))
			.Select(f => (f, -1L))
			.ToList();
		return await ImportFilesWithSizesInternalAsync(files, progress, ct);
	}

	private async Task<(int Added, int Skipped, int Failed)> ImportFilesWithSizesInternalAsync(List<(string FullPath, long Length)> files, IProgress<(string file, int total)>? progress, CancellationToken ct)
	{
		if (files.Count == 0) return (0, 0, 0);

		int added = 0;
		int skipped = 0;
		int failed = 0;
		int processedCount = 0;

		List<ExistingTrackInfo> existingTracks;
		await _dbGate.WaitAsync(ct);
		try
		{
			existingTracks = await _db.Tracks
				.AsNoTracking()
				.Select(t => new ExistingTrackInfo(t.FilePath, t.FileSize, t.Title, t.Artist, t.DurationMilliseconds))
				.ToListAsync(ct);
		}
		finally
		{
			_dbGate.Release();
		}

		var existingPaths = new HashSet<string>(existingTracks.Select(t => NormalizePath(t.FilePath)), StringComparer.OrdinalIgnoreCase);
		var existingFileSigs = new HashSet<string>(existingTracks.Where(t => t.FileSize > 0).Select(t => BuildFileSignature(t.FilePath, t.FileSize)), StringComparer.OrdinalIgnoreCase);
		var existingContentSigs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (var t in existingTracks)
		{
			string? sig = BuildContentSignature(t.Title, t.Artist, t.DurationMilliseconds);
			if (sig != null) existingContentSigs.Add(sig);
		}

		var sharedFolderCoverCache = new ConcurrentDictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
		var pendingBatch = new List<Track>(512);
		int parallelism = Math.Clamp(Environment.ProcessorCount, 4, 8);
		SemaphoreSlim semaphore = new SemaphoreSlim(parallelism);

		async Task FlushBatchAsync()
		{
			List<Track> toInsert;
			lock (existingPaths)
			{
				if (pendingBatch.Count == 0) return;
				toInsert = new List<Track>(pendingBatch);
				pendingBatch.Clear();
			}

			await BulkInsertTracksAsync(toInsert, ct);
		}

		int reportInterval = Math.Max(1, files.Count / 100);
		await Task.WhenAll(files.Select(async item =>
		{
			string rawFile = item.FullPath;
			long knownSize = item.Length;
			await semaphore.WaitAsync(ct);
			bool shouldFlush = false;
			try
			{
				string file = NormalizePath(rawFile);
				long fileSize = knownSize >= 0 ? knownSize : 0;
				if (knownSize < 0)
				{
					try { fileSize = new FileInfo(file).Length; } catch { }
				}
				string fileSig = BuildFileSignature(file, fileSize);

				lock (existingPaths)
				{
					if (existingPaths.Contains(file) || (fileSize > 0 && existingFileSigs.Contains(fileSig)))
					{
						Interlocked.Increment(ref skipped);
						return;
					}
				}

				(Track track, _) = _metadata.ReadTrackWithCover(file, _coverDir, sharedFolderCoverCache, fileSize);
				track.FilePath = file;
				string? contentSig = BuildContentSignature(track.Title, track.Artist, track.DurationMilliseconds);

				lock (existingPaths)
				{
					if (!existingPaths.Add(file) ||
						(fileSize > 0 && !existingFileSigs.Add(fileSig)) ||
						(contentSig != null && !existingContentSigs.Add(contentSig)))
					{
						Interlocked.Increment(ref skipped);
						return;
					}
				}

				lock (existingPaths)
				{
					pendingBatch.Add(track);
					Interlocked.Increment(ref added);
					if (pendingBatch.Count >= 500)
					{
						shouldFlush = true;
					}
				}
				if (shouldFlush)
				{
					await FlushBatchAsync();
				}
			}
			catch
			{
				Interlocked.Increment(ref failed);
			}
			finally
			{
				semaphore.Release();
			}
			int done = Interlocked.Increment(ref processedCount);
			if (progress != null && (done % reportInterval == 0 || done == files.Count))
			{
				progress.Report((rawFile, files.Count));
			}
		}));

		await FlushBatchAsync();
		return (Added: added, Skipped: skipped, Failed: failed);
	}

	private static IQueryable<Track> ProjectSlimTracks(IQueryable<Track> query)
	{
		return query.Select(t => new Track
		{
			Id = t.Id,
			FilePath = t.FilePath,
			Title = t.Title,
			Artist = t.Artist,
			Album = t.Album,
			AlbumArtist = t.AlbumArtist,
			Genre = t.Genre,
			Year = t.Year,
			TrackNumber = t.TrackNumber,
			DiscNumber = t.DiscNumber,
			DurationMilliseconds = t.DurationMilliseconds,
			SampleRate = t.SampleRate,
			BitDepth = t.BitDepth,
			Bitrate = t.Bitrate,
			Format = t.Format,
			FileSize = t.FileSize,
			CoverPath = t.CoverPath,
			AddedAt = t.AddedAt,
			LastPlayedAt = t.LastPlayedAt,
			PlayCount = t.PlayCount,
			IsFavorite = t.IsFavorite
		});
	}

	private sealed record ExistingTrackInfo(string FilePath, long FileSize, string Title, string Artist, long DurationMilliseconds);

	private static bool IsNetworkUrl(string? path)
	{
		return !string.IsNullOrWhiteSpace(path) &&
			(path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
			 path.StartsWith("https://", StringComparison.OrdinalIgnoreCase));
	}

	public async Task<List<Track>> GetAllTracksAsync()
	{
		await _dbGate.WaitAsync();
		try
		{
			return await ProjectSlimTracks(
				_db.Tracks.AsNoTracking()
					.OrderBy(t => t.Album)
					.ThenBy(t => t.DiscNumber)
					.ThenBy(t => t.TrackNumber))
				.ToListAsync();
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task UpdateTrackIntegrityAsync(long trackId, string? title, string? artist, string? album, string? embeddedLyrics, string? coverPath)
	{
		await _dbGate.WaitAsync();
		try
		{
			Track? existing = await _db.Tracks.FirstOrDefaultAsync(t => t.Id == trackId);
			if (existing == null) return;
			if (!string.IsNullOrWhiteSpace(title)) existing.Title = title;
			if (!string.IsNullOrWhiteSpace(artist)) existing.Artist = artist;
			if (!string.IsNullOrWhiteSpace(album)) existing.Album = album;
			if (!string.IsNullOrWhiteSpace(embeddedLyrics)) existing.EmbeddedLyrics = embeddedLyrics;
			if (!string.IsNullOrWhiteSpace(coverPath)) existing.CoverPath = coverPath;
			await _db.SaveChangesAsync();
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<Track?> GetTrackByIdAsync(long id)
	{
		await _dbGate.WaitAsync();
		try
		{
			return await _db.Tracks.FirstOrDefaultAsync((Track t) => t.Id == id);
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<List<Track>> GetTracksAsync(string? search = null)
	{
		List<Track> all = await GetAllTracksAsync();
		return FilterAndRankTracks(all, search);
	}

	public static List<Track> FilterAndRankTracks(IReadOnlyList<Track> all, string? search)
	{
		if (all.Count == 0) return new List<Track>();
		if (string.IsNullOrWhiteSpace(search))
		{
			return all is List<Track> list ? list : all.ToList();
		}

		string trimmed = search.Trim();
		string[] tokens = trimmed.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var scored = new List<(Track Track, int Score)>(Math.Min(all.Count, 256));
		for (int i = 0; i < all.Count; i++)
		{
			Track t = all[i];
			int score = ScoreTrackMatch(t, trimmed, tokens);
			if (score > 0)
			{
				scored.Add((t, score));
			}
		}
		scored.Sort((a, b) =>
		{
			int cmp = b.Score.CompareTo(a.Score);
			if (cmp != 0) return cmp;
			cmp = string.Compare(a.Track.Album, b.Track.Album, StringComparison.Ordinal);
			if (cmp != 0) return cmp;
			return a.Track.TrackNumber.CompareTo(b.Track.TrackNumber);
		});
		var result = new List<Track>(scored.Count);
		for (int i = 0; i < scored.Count; i++)
		{
			result.Add(scored[i].Track);
		}
		return result;
	}

	public static int ScoreTrackMatch(Track t, string fullQuery, string[] tokens)
	{
		ReadOnlySpan<char> fileName = ReadOnlySpan<char>.Empty;
		if (!string.IsNullOrEmpty(t.FilePath))
		{
			try { fileName = Path.GetFileNameWithoutExtension(t.FilePath.AsSpan()); } catch { }
		}

		ReadOnlySpan<char> title = (t.Title ?? string.Empty).AsSpan();
		ReadOnlySpan<char> artist = (t.Artist ?? string.Empty).AsSpan();
		ReadOnlySpan<char> album = (t.Album ?? string.Empty).AsSpan();
		ReadOnlySpan<char> albumArtist = (t.AlbumArtist ?? string.Empty).AsSpan();
		ReadOnlySpan<char> genre = (t.Genre ?? string.Empty).AsSpan();

		int totalScore = 0;
		for (int i = 0; i < tokens.Length; i++)
		{
			ReadOnlySpan<char> tok = tokens[i].AsSpan();
			int bestTokenScore = ScoreFieldMatch(title, tok);
			int s;
			if ((s = ScoreFieldMatch(artist, tok)) > bestTokenScore) bestTokenScore = s;
			if ((s = ScoreFieldMatch(album, tok)) > bestTokenScore) bestTokenScore = s;
			if ((s = ScoreFieldMatch(albumArtist, tok)) > bestTokenScore) bestTokenScore = s;
			if ((s = ScoreFieldMatch(genre, tok)) > bestTokenScore) bestTokenScore = s;
			if ((s = ScoreFieldMatch(fileName, tok)) > bestTokenScore) bestTokenScore = s;

			if (bestTokenScore == 0) return 0;
			totalScore += bestTokenScore;
		}

		ReadOnlySpan<char> fullSpan = fullQuery.AsSpan();
		totalScore += ScoreFieldMatch(title, fullSpan) * 2;
		totalScore += ScoreFieldMatch(artist, fullSpan);
		totalScore += ScoreFieldMatch(album, fullSpan);
		return totalScore;
	}

	public static int ScoreFieldMatch(string? field, string query)
	{
		if (string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(query)) return 0;
		return ScoreFieldMatch(field.AsSpan(), query.AsSpan());
	}

	public static int ScoreFieldMatch(ReadOnlySpan<char> field, ReadOnlySpan<char> query)
	{
		ReadOnlySpan<char> f = field.Trim();
		ReadOnlySpan<char> q = query.Trim();
		if (f.IsEmpty || q.IsEmpty) return 0;
		if (f.Equals(q, StringComparison.OrdinalIgnoreCase)) return 100;
		if (f.StartsWith(q, StringComparison.OrdinalIgnoreCase)) return 80;
		if (f.Contains(q, StringComparison.OrdinalIgnoreCase)) return 60;

		if (q.Length >= 2 && IsSubsequence(f, q)) return 25;
		return 0;
	}

	private static bool IsSubsequence(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern)
	{
		int pi = 0;
		for (int ti = 0; ti < text.Length && pi < pattern.Length; ti++)
		{
			if (char.ToUpperInvariant(text[ti]) == char.ToUpperInvariant(pattern[pi]))
			{
				pi++;
			}
		}
		return pi == pattern.Length;
	}

	public async Task<List<Track>> GetRecentAsync(int limit = 50)
	{
		await _dbGate.WaitAsync();
		try
		{
			return await ProjectSlimTracks(
				_db.Tracks.AsNoTracking()
					.Where(t => t.LastPlayedAt != default(DateTime))
					.OrderByDescending(t => t.LastPlayedAt)
					.Take(limit))
				.ToListAsync();
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<List<Track>> GetFavoritesAsync()
	{
		await _dbGate.WaitAsync();
		try
		{
			return await ProjectSlimTracks(
				_db.Tracks.AsNoTracking()
					.Where(t => t.IsFavorite)
					.OrderByDescending(t => t.AddedAt))
				.ToListAsync();
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<List<Album>> GetAlbumsAsync()
	{
		var tracks = await GetAllTracksAsync();
		return BuildAlbumsFromTracks(tracks);
	}

	public static List<Album> BuildAlbumsFromTracks(IEnumerable<Track> tracks)
	{
		return tracks
			.GroupBy(t => (Album: t.Album, AlbumArtist: t.AlbumArtist))
			.Select(g =>
			{
				var albumTracks = g.OrderBy(t => t.DiscNumber).ThenBy(t => t.TrackNumber).ToList();
				string? cover = null;
				int year = 0;
				for (int i = 0; i < albumTracks.Count; i++)
				{
					var t = albumTracks[i];
					if (year == 0 && t.Year != 0) year = t.Year;
					if (cover == null && !string.IsNullOrWhiteSpace(t.CoverPath)) cover = t.CoverPath;
					if (cover != null && year != 0) break;
				}
				return new Album
				{
					Name = g.Key.Album,
					Artist = g.Key.AlbumArtist,
					Year = year,
					CoverPath = cover,
					Tracks = albumTracks
				};
			})
			.OrderBy(a => a.Name)
			.ToList();
	}

	public async Task UpdateCoverPathAsync(long trackId, string coverPath)
	{
		await _dbGate.WaitAsync();
		try
		{
			Track track = await _db.Tracks.FindAsync(trackId);
			if (track != null)
			{
				track.CoverPath = coverPath;
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task UpdatePlayStateAsync(long trackId)
	{
		await _dbGate.WaitAsync();
		try
		{
			Track track = await _db.Tracks.FindAsync(trackId);
			if (track != null)
			{
				track.LastPlayedAt = DateTime.Now;
				track.PlayCount++;
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task ToggleFavoriteAsync(long trackId)
	{
		await _dbGate.WaitAsync();
		try
		{
			Track track = await _db.Tracks.FindAsync(trackId);
			if (track != null)
			{
				track.IsFavorite = !track.IsFavorite;
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task RemoveTrackAsync(long trackId)
	{
		await _dbGate.WaitAsync();
		try
		{
			Track track = await _db.Tracks.FindAsync(trackId);
			if (track != null)
			{
				_db.Tracks.Remove(track);
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task BulkInsertTracksAsync(IEnumerable<Track> tracks, CancellationToken ct = default)
	{
		await _dbGate.WaitAsync(ct);
		bool prevDetect = _db.ChangeTracker.AutoDetectChangesEnabled;
		try
		{
			_db.ChangeTracker.AutoDetectChangesEnabled = false;
			await _db.Tracks.AddRangeAsync(tracks, ct);
			await _db.SaveChangesAsync(ct);
		}
		finally
		{
			_db.ChangeTracker.Clear();
			_db.ChangeTracker.AutoDetectChangesEnabled = prevDetect;
			_dbGate.Release();
		}
	}

	public async Task<(bool Added, bool Updated)> ImportFileAsync(string path)
	{
		var res = await ImportFilesBatchAsync(new[] { path });
		return (Added: res.Added > 0, Updated: false);
	}

	private static void ApplyMetadata(Track existing, Track track)
	{
		existing.Title = track.Title;
		existing.Artist = track.Artist;
		existing.Album = track.Album;
		existing.AlbumArtist = track.AlbumArtist;
		existing.Genre = track.Genre;
		existing.Year = track.Year;
		existing.TrackNumber = track.TrackNumber;
		existing.DiscNumber = track.DiscNumber;
		existing.DurationMilliseconds = track.DurationMilliseconds;
		existing.SampleRate = track.SampleRate;
		existing.BitDepth = track.BitDepth;
		existing.Bitrate = track.Bitrate;
		existing.FileSize = track.FileSize;
		existing.Format = track.Format;
	}

	public async Task<int> RemoveMissingFilesAsync()
	{
		await _dbGate.WaitAsync();
		try
		{
			List<Track> list = await _db.Tracks.ToListAsync();
			int removed = 0;
			foreach (Track item in list)
			{
				if (IsNetworkUrl(item.FilePath))
				{
					continue;
				}
				if (string.IsNullOrWhiteSpace(item.FilePath) || !File.Exists(item.FilePath))
				{
					_db.Tracks.Remove(item);
					removed++;
				}
			}
			if (removed > 0)
			{
				await _db.SaveChangesAsync();
			}
			return removed;
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<int> CountAsync()
	{
		await _dbGate.WaitAsync();
		try
		{
			return await _db.Tracks.CountAsync();
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<List<Playlist>> GetPlaylistsAsync()
	{
		await _dbGate.WaitAsync();
		try
		{
			return await _db.Playlists.ToListAsync();
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task SavePlaylistAsync(Playlist playlist)
	{
		await _dbGate.WaitAsync();
		try
		{
			Playlist playlist2 = await _db.Playlists.FindAsync(playlist.Id);
			if (playlist2 == null)
			{
				_db.Playlists.Add(playlist);
			}
			else
			{
				playlist2.Name = playlist.Name;
				playlist2.TrackIds = playlist.TrackIds;
			}
			await _db.SaveChangesAsync();
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task DeletePlaylistAsync(long id)
	{
		await _dbGate.WaitAsync();
		try
		{
			Playlist playlist = await _db.Playlists.FindAsync(id);
			if (playlist != null)
			{
				_db.Playlists.Remove(playlist);
				await _db.SaveChangesAsync();
			}
		}
		catch
		{
			_db.ChangeTracker.Clear();
			throw;
		}
		finally
		{
			_dbGate.Release();
		}
	}

	public async Task<(int RemovedMissingTracks, int ClearedCoverFiles, long FreedBytes)> ClearLibraryCacheAsync()
	{
		int removedMissing = 0;
		int clearedCovers = 0;
		long freedBytes = 0;

		if (Directory.Exists(_coverDir))
		{
			foreach (string file in Directory.EnumerateFiles(_coverDir))
			{
				try
				{
					long len = new FileInfo(file).Length;
					File.Delete(file);
					clearedCovers++;
					freedBytes += len;
				}
				catch
				{
				}
			}
		}
		_metadata.ClearCoverCache();

		await _dbGate.WaitAsync();
		try
		{
			var allTracks = await _db.Tracks.ToListAsync();
			var missing = new List<Track>();
			foreach (var t in allTracks)
			{
				if (string.IsNullOrWhiteSpace(t.FilePath) || !File.Exists(t.FilePath))
				{
					missing.Add(t);
				}
				else if (!string.IsNullOrEmpty(t.CoverPath) && !File.Exists(t.CoverPath))
				{
					t.CoverPath = null;
				}
			}
			if (missing.Count > 0)
			{
				_db.Tracks.RemoveRange(missing);
				removedMissing = missing.Count;
			}
			await _db.SaveChangesAsync();
			_db.ChangeTracker.Clear();
			try
			{
				await _db.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(TRUNCATE); VACUUM;");
			}
			catch
			{
			}
		}
		finally
		{
			_dbGate.Release();
		}

		return (removedMissing, clearedCovers, freedBytes);
	}

	public void Dispose()
	{
		_db.Dispose();
		SqliteConnection.ClearAllPools();
	}
}
