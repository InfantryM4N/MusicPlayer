
namespace MusicPlayer.Models;

public class PlaylistTrack
{
    public long PlaylistId { get; set; }

    public long TrackId { get; set; }

    public int Position { get; set; }

    public DateTimeOffset AddedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public Playlist Playlist { get; set; } = null!;

    public Track Track { get; set; } = null!;
}
