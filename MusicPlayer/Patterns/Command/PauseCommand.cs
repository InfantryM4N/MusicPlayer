
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Command;

public sealed class PauseCommand : IPlayerCommand
{
    private readonly PlaybackService _playbackService;

    public PauseCommand(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public void Execute()
    {
        _playbackService.Pause();
    }
}
