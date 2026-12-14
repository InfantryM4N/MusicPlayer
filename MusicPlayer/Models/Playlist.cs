
namespace MusicPlayer.Models;

public class Playlist
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTimeOffset DateCreated { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset DateModified { get; set; }
        = DateTimeOffset.UtcNow;

    public ICollection<PlaylistTrack> PlaylistTracks { get; set; }
        = new List<PlaylistTrack>();

    public void Create()
    {
        DateCreated = DateTimeOffset.UtcNow;
        DateModified = DateTimeOffset.UtcNow;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Playlist name cannot be empty.");

        Name = name.Trim();
        DateModified = DateTimeOffset.UtcNow;
    }

    public void AddTrack(Track track)
    {
        if (track == null)
            throw new ArgumentNullException(nameof(track));

        if (PlaylistTracks.Any(x => x.TrackId == track.Id))
            return;

        PlaylistTracks.Add(new PlaylistTrack
        {
            Track = track,
            Position = PlaylistTracks.Count,
            AddedAt = DateTimeOffset.UtcNow
        });

        DateModified = DateTimeOffset.UtcNow;
    }

    public void RemoveTrack(Track track)
    {
        var item = PlaylistTracks.FirstOrDefault(
            x => x.TrackId == track.Id);

        if (item == null)
            return;

        PlaylistTracks.Remove(item);

        var position = 0;
        foreach (var playlistTrack in PlaylistTracks
                     .OrderBy(x => x.Position))
        {
            playlistTrack.Position = position++;
        }

        DateModified = DateTimeOffset.UtcNow;
    }

    public void MoveTrack(int from, int to)
    {
        var items = PlaylistTracks
            .OrderBy(x => x.Position)
            .ToList();

        if (from < 0 || from >= items.Count ||
            to < 0 || to >= items.Count)
            throw new ArgumentOutOfRangeException();

        var item = items[from];
        items.RemoveAt(from);
        items.Insert(to, item);

        for (int i = 0; i < items.Count; i++)
            items[i].Position = i;

        DateModified = DateTimeOffset.UtcNow;
    }
}
