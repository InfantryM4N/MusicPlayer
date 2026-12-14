
namespace MusicPlayer.Models;

public enum PlaybackStatus
{
    Stopped,
    Playing,
    Paused
}

public enum RepeatMode
{
    Off,
    RepeatTrack,
    RepeatQueue
}

public class PlayerState
{
    public long? CurrentTrackId { get; set; }

    public PlaybackStatus Status { get; set; }
        = PlaybackStatus.Stopped;

    public TimeSpan Position { get; set; }
        = TimeSpan.Zero;

    public double Volume { get; set; } = 1.0;

    public bool IsShuffleEnabled { get; set; }

    public RepeatMode RepeatMode { get; set; }
        = RepeatMode.Off;

    public List<long> Queue { get; set; } = [];

    public int CurrentIndex { get; set; } = -1;

    public bool HasCurrentTrack =>
        CurrentTrackId.HasValue;

    public void SetQueue(IEnumerable<long> trackIds)
    {
        Queue = trackIds.Distinct().ToList();

        CurrentIndex = Queue.Count > 0 ? 0 : -1;

        CurrentTrackId = CurrentIndex >= 0
            ? Queue[CurrentIndex]
            : null;

        Position = TimeSpan.Zero;
        Status = PlaybackStatus.Stopped;
    }

    public void SetCurrentTrack(long trackId)
    {
        int index = Queue.IndexOf(trackId);

        if (index < 0)
        {
            Queue.Add(trackId);
            index = Queue.Count - 1;
        }

        CurrentIndex = index;
        CurrentTrackId = trackId;
        Position = TimeSpan.Zero;
        Status = PlaybackStatus.Stopped;
    }

    public void SetVolume(double volume)
    {
        Volume = Math.Clamp(volume, 0.0, 1.0);
    }

    public void Reset()
    {
        CurrentTrackId = null;
        Status = PlaybackStatus.Stopped;
        Position = TimeSpan.Zero;
        Queue.Clear();
        CurrentIndex = -1;
    }
}
