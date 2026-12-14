namespace MusicPlayer.Models;

public class Track
{
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Artist { get; set; }

    public string? Album { get; set; }

    public TimeSpan Duration { get; set; }

    public DateTimeOffset DateAdded { get; set; }
        = DateTimeOffset.UtcNow;

    public AudioFile? AudioFile { get; set; }

    public ICollection<PlaylistTrack> PlaylistTracks { get; set; }
        = new List<PlaylistTrack>();

    public string GetMetadata()
    {
        return $"{Title} - {Artist ?? "Unknown artist"}";
    }

    public void UpdateMetadata(
        string title,
        string? artist,
        string? album)
    {
        Title = title;
        Artist = artist;
        Album = album;
    }
}
