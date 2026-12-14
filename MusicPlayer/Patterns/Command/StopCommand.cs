
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Command;

public sealed class StopCommand : IPlayerCommand
{
    private readonly PlaybackService _playbackService;

    public StopCommand(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public void Execute()
    {
        _playbackService.Stop();
    }
}
