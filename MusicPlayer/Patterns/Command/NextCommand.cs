
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Command;

public sealed class NextCommand : IPlayerCommand
{
    private readonly PlaybackService _playbackService;

    public NextCommand(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public void Execute()
    {
        _playbackService.Next();
    }
}
