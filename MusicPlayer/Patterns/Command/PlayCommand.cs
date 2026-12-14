
using MusicPlayer.Services;

namespace MusicPlayer.Patterns.Command;

public sealed class PlayCommand : IPlayerCommand
{
    private readonly PlaybackService _playbackService;

    public PlayCommand(PlaybackService playbackService)
    {
        _playbackService = playbackService;
    }

    public void Execute()
    {
        _playbackService.Play();
    }
}
