namespace MusicPlayer.Models;

public class AudioFile
{
    public long Id { get; set; }

    public long TrackId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public AudioFormat Format { get; set; }

    public Track Track { get; set; } = null!;

    public bool Validate()
    {
        return File.Exists(FilePath)
            && SizeBytes >= 0;
    }

    public AudioFormat DetectFormat()
    {
        return Extension.ToLowerInvariant() switch
        {
            ".mp3" => AudioFormat.MP3,
            ".wav" => AudioFormat.WAV,
            ".flac" => AudioFormat.FLAC,
            ".aac" => AudioFormat.AAC,
            ".ogg" => AudioFormat.OGG,
            _ => throw new NotSupportedException(
                $"Unsupported audio format: {Extension}")
        };

    }
}
