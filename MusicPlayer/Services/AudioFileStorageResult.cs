using MusicPlayer.Models;

namespace MusicPlayer.Services;

public class AudioFileStorageResult
{
    public string FileName { get; set; } = string.Empty;

    public string RelativePath { get; set; } = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public AudioFormat Format { get; set; }

    public TimeSpan Duration { get; set; }

    public string? Title { get; set; }

    public string? Artist { get; set; }

    public string? Album { get; set; }
}
