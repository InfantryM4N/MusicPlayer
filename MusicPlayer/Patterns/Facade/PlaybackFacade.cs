
using MusicPlayer.Models;
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Facade;

public sealed class PlaybackFacade
{
    private readonly PlaybackService _playbackService;

    public PlaybackFacade(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public PlayerState GetState()
    {
        return _playbackService.GetState();
    }

    public void SetQueue(IEnumerable<long> trackIds)
    {
        _playbackService.SetQueue(trackIds);
    }

    public void Play()
    {
        _playbackService.Play();
    }

    public void Pause()
    {
        _playbackService.Pause();
    }

    public void Stop()
    {
        _playbackService.Stop();
    }

    public long? Next()
    {
        return _playbackService.Next();
    }

    public long? Previous()
    {
        return _playbackService.Previous();
    }

    public long? SelectTrack(long trackId)
    {
        return _playbackService.SelectTrack(trackId);
    }

    public void SetVolume(double volume)
    {
        _playbackService.SetVolume(volume);
    }

    public void SetShuffle(bool enabled)
    {
        _playbackService.SetShuffle(enabled);
    }

    public void SetRepeatMode(RepeatMode mode)
    {
        _playbackService.SetRepeatMode(mode);
    }

    public long? OnTrackEnded()
    {
        return _playbackService.OnTrackEnded();
    }

    public int SaveState()
    {
        return _playbackService.SaveState();
    }

    public bool RestorePreviousState()
    {
        return _playbackService.RestorePreviousState();
    }

    public int GetSavedStatesCount()
    {
        return _playbackService.GetSavedStatesCount();
    }

    public void ClearSavedStates()
    {
        _playbackService.ClearSavedStates();
    }
}
