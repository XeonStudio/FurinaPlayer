using System;
using System.Collections.Generic;

namespace FurinaPlayer.Core.Models;

public sealed class ImportedStreamingPlaylist
{
	public string Key { get; set; } = string.Empty;
	public long PlaylistId { get; set; }
	public string ExternalId { get; set; } = string.Empty;
	public string Platform { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string Creator { get; set; } = string.Empty;
	public string SourceUrl { get; set; } = string.Empty;
	public string? CoverUrl { get; set; }
	public bool IsUserCreated { get; set; }
	public DateTime ImportedAtUtc { get; set; } = DateTime.UtcNow;
	public List<ImportedStreamingTrack> Tracks { get; set; } = new();
}

public sealed class ImportedStreamingTrack
{
	public long Id { get; set; }
	public string? SongMid { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Artist { get; set; } = string.Empty;
	public string Album { get; set; } = string.Empty;
	public string StreamUrl { get; set; } = string.Empty;
	public string? CoverUrl { get; set; }
	public long DurationMilliseconds { get; set; }
	public string Quality { get; set; } = string.Empty;
	public string Source { get; set; } = string.Empty;
}
