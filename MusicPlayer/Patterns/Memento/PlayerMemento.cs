
using MusicPlayer.Models;

namespace MusicPlayer.Patterns.Memento;

public sealed class PlayerMemento
{
    public long? CurrentTrackId { get; }
    public PlaybackStatus Status { get; }
    public TimeSpan Position { get; }
    public double Volume { get; }
    public bool IsShuffleEnabled { get; }
    public RepeatMode RepeatMode { get; }
    public IReadOnlyList<long> Queue { get; }
    public int CurrentIndex { get; }

    public PlayerMemento(PlayerState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        CurrentTrackId = state.CurrentTrackId;
        Status = state.Status;
        Position = state.Position;
        Volume = state.Volume;
        IsShuffleEnabled = state.IsShuffleEnabled;
        RepeatMode = state.RepeatMode;
        Queue = Array.AsReadOnly(state.Queue.ToArray());
        CurrentIndex = state.CurrentIndex;
    }

    public PlayerState Restore()
    {
        return new PlayerState
        {
            CurrentTrackId = CurrentTrackId,
            Status = Status,
            Position = Position,
            Volume = Volume,
            IsShuffleEnabled = IsShuffleEnabled,
            RepeatMode = RepeatMode,
            Queue = Queue.ToList(),
            CurrentIndex = CurrentIndex
        };
    }
}
