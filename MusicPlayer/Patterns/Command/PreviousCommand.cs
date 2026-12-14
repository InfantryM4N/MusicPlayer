
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Command;

public sealed class PreviousCommand : IPlayerCommand
{
    private readonly PlaybackService _playbackService;

    public PreviousCommand(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public void Execute()
    {
        _playbackService.Previous();
    }
}
