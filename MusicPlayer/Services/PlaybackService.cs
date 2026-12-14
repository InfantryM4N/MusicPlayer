
using MusicPlayer.Models;
using MusicPlayer.Patterns.Memento;

namespace MusicPlayer.Services;

public class PlaybackService
{
    private readonly object _lock = new();
    private readonly Random _random = new();

    private readonly PlayerMementoHistory _mementoHistory = new();

    private PlayerState _state = new();

    public PlayerState GetState()
    {
        lock (_lock)
        {
            return CopyState();
        }
    }

    public void SetQueue(IEnumerable<long> trackIds)
    {
        lock (_lock)
        {
            _state.SetQueue(trackIds);
        }
    }

    public void Play()
    {
        lock (_lock)
        {
            if (!_state.HasCurrentTrack && _state.Queue.Count > 0)
            {
                _state.CurrentIndex = 0;
                _state.CurrentTrackId = _state.Queue[0];
            }

            if (_state.HasCurrentTrack)
            {
                _state.Status = PlaybackStatus.Playing;
            }
        }
    }

    public void Pause()
    {
        lock (_lock)
        {
            if (_state.Status == PlaybackStatus.Playing)
            {
                _state.Status = PlaybackStatus.Paused;
            }
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            _state.Status = PlaybackStatus.Stopped;
            _state.Position = TimeSpan.Zero;
        }
    }

    public void SetPosition(TimeSpan position)
    {
        lock (_lock)
        {
            _state.Position = position < TimeSpan.Zero
                ? TimeSpan.Zero
                : position;
        }
    }

    public void SetVolume(double volume)
    {
        lock (_lock)
        {
            _state.SetVolume(volume);
        }
    }

    public void SetShuffle(bool enabled)
    {
        lock (_lock)
        {
            _state.IsShuffleEnabled = enabled;
        }
    }

    public void SetRepeatMode(RepeatMode mode)
    {
        lock (_lock)
        {
            _state.RepeatMode = mode;
        }
    }

    public long? Next()
    {
        lock (_lock)
        {
            return MoveNext();
        }
    }

    public long? Previous()
    {
        lock (_lock)
        {
            if (_state.Queue.Count == 0 || _state.CurrentIndex < 0)
                return null;

            if (_state.IsShuffleEnabled)
                return MoveToRandomTrack();

            if (_state.CurrentIndex > 0)
            {
                _state.CurrentIndex--;
            }
            else if (_state.RepeatMode == RepeatMode.RepeatQueue)
            {
                _state.CurrentIndex = _state.Queue.Count - 1;
            }
            else
            {
                _state.Position = TimeSpan.Zero;
                return _state.CurrentTrackId;
            }

            return SelectCurrentTrack();
        }
    }

    public long? SelectTrack(long trackId)
    {
        lock (_lock)
        {
            _state.SetCurrentTrack(trackId);
            _state.Status = PlaybackStatus.Playing;

            return _state.CurrentTrackId;
        }
    }

    public long? OnTrackEnded()
    {
        lock (_lock)
        {
            if (_state.RepeatMode == RepeatMode.RepeatTrack)
            {
                _state.Position = TimeSpan.Zero;
                _state.Status = PlaybackStatus.Playing;

                return _state.CurrentTrackId;
            }

            return MoveNext();
        }
    }

    // Memento: create a snapshot of the current player state.
    public int SaveState()
    {
        lock (_lock)
        {
            var memento = new PlayerMemento(CopyState());

            _mementoHistory.Save(memento);

            return _mementoHistory.Count;
        }
    }

    // Memento: restore the most recently saved player state.
    public bool RestorePreviousState()
    {
        lock (_lock)
        {
            var memento = _mementoHistory.RestorePrevious();

            if (memento == null)
                return false;

            _state = memento.Restore();

            return true;
        }
    }

    public int GetSavedStatesCount()
    {
        lock (_lock)
        {
            return _mementoHistory.Count;
        }
    }

    public void ClearSavedStates()
    {
        lock (_lock)
        {
            _mementoHistory.Clear();
        }
    }

    private long? MoveNext()
    {
        if (_state.Queue.Count == 0)
            return null;

        if (_state.CurrentIndex < 0)
        {
            _state.CurrentIndex = 0;
            return SelectCurrentTrack();
        }

        if (_state.IsShuffleEnabled)
            return MoveToRandomTrack();

        if (_state.CurrentIndex < _state.Queue.Count - 1)
        {
            _state.CurrentIndex++;
            return SelectCurrentTrack();
        }

        if (_state.RepeatMode == RepeatMode.RepeatQueue)
        {
            _state.CurrentIndex = 0;
            return SelectCurrentTrack();
        }

        _state.Status = PlaybackStatus.Stopped;
        _state.Position = TimeSpan.Zero;

        return null;
    }

    private long? MoveToRandomTrack()
    {
        if (_state.Queue.Count == 0)
            return null;

        if (_state.Queue.Count == 1)
        {
            _state.CurrentIndex = 0;
            return SelectCurrentTrack();
        }

        int nextIndex;

        do
        {
            nextIndex = _random.Next(_state.Queue.Count);
        }
        while (nextIndex == _state.CurrentIndex);

        _state.CurrentIndex = nextIndex;

        return SelectCurrentTrack();
    }

    private long? SelectCurrentTrack()
    {
        if (_state.CurrentIndex < 0 ||
            _state.CurrentIndex >= _state.Queue.Count)
        {
            _state.CurrentTrackId = null;
            _state.Status = PlaybackStatus.Stopped;

            return null;
        }

        _state.CurrentTrackId = _state.Queue[_state.CurrentIndex];
        _state.Position = TimeSpan.Zero;
        _state.Status = PlaybackStatus.Playing;

        return _state.CurrentTrackId;
    }

    private PlayerState CopyState()
    {
        return new PlayerState
        {
            CurrentTrackId = _state.CurrentTrackId,
            Status = _state.Status,
            Position = _state.Position,
            Volume = _state.Volume,
            IsShuffleEnabled = _state.IsShuffleEnabled,
            RepeatMode = _state.RepeatMode,
            Queue = [.. _state.Queue],
            CurrentIndex = _state.CurrentIndex
        };
    }
}
