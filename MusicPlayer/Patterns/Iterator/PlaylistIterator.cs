
using System.Collections;
using MusicPlayer.Models;

namespace MusicPlayer.Patterns.Iterator;

public sealed class PlaylistIterator : IEnumerator<Track>
{
    private readonly List<Track> _tracks;
    private int _position = -1;

    public PlaylistIterator(Playlist playlist)
    {
        ArgumentNullException.ThrowIfNull(playlist);

        _tracks = playlist.PlaylistTracks
            .Where(item => item.Track != null)
            .OrderBy(item => item.Position)
            .Select(item => item.Track)
            .ToList();
    }

    public Track Current
    {
        get
        {
            if (_position < 0 || _position >= _tracks.Count)
            {
                throw new InvalidOperationException(
                    "Iterator is not positioned on a valid track.");
            }

            return _tracks[_position];
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (_position < _tracks.Count)
        {
            _position++;
        }

        return _position < _tracks.Count;
    }

    public void Reset()
    {
        _position = -1;
    }

    public void Dispose()
    {
        // No unmanaged resources to release.
    }
}
