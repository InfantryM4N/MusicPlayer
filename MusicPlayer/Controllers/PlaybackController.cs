using Microsoft.AspNetCore.Mvc;
using MusicPlayer.Models;
using MusicPlayer.Patterns.Command;
using MusicPlayer.Patterns.Facade;
using MusicPlayer.Services;

namespace MusicPlayer.Controllers;

[ApiController]
[Route("api/player")]
public sealed class PlaybackController : ControllerBase
{
    private readonly PlaybackFacade _playbackFacade;
    private readonly PlaybackService _playbackService;
    private readonly PlayerCommandInvoker _commandInvoker;

    public PlaybackController(
        PlaybackFacade playbackFacade,
        PlaybackService playbackService,
        PlayerCommandInvoker commandInvoker)
    {
        _playbackFacade = playbackFacade;
        _playbackService = playbackService;
        _commandInvoker = commandInvoker;
    }

    [HttpGet("state")]
    public IActionResult GetState()
    {
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("queue")]
    public IActionResult SetQueue([FromBody] QueueRequest request)
    {
        _playbackFacade.SetQueue(request.TrackIds);
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("play")]
    public IActionResult Play()
    {
        _commandInvoker.Execute(new PlayCommand(_playbackService));
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("pause")]
    public IActionResult Pause()
    {
        _commandInvoker.Execute(new PauseCommand(_playbackService));
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("stop")]
    public IActionResult Stop()
    {
        _commandInvoker.Execute(new StopCommand(_playbackService));
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("next")]
    public IActionResult Next()
    {
        _commandInvoker.Execute(new NextCommand(_playbackService));
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("previous")]
    public IActionResult Previous()
    {
        _commandInvoker.Execute(new PreviousCommand(_playbackService));
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("select/{trackId:long}")]
    public IActionResult SelectTrack(long trackId)
    {
        _playbackFacade.SelectTrack(trackId);
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("volume")]
    public IActionResult SetVolume([FromBody] VolumeRequest request)
    {
        _playbackFacade.SetVolume(request.Volume);
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("shuffle")]
    public IActionResult SetShuffle([FromBody] ShuffleRequest request)
    {
        _playbackFacade.SetShuffle(request.Enabled);
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("repeat")]
    public IActionResult SetRepeatMode([FromBody] RepeatRequest request)
    {
        _playbackFacade.SetRepeatMode(request.Mode);
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("ended")]
    public IActionResult OnTrackEnded()
    {
        _playbackFacade.OnTrackEnded();
        return Ok(_playbackFacade.GetState());
    }

    [HttpPost("save-state")]
    public IActionResult SaveState()
    {
        _playbackFacade.SaveState();
        return Ok(new
        {
            Message = "Стан програвача збережено.",
            SavedStatesCount = _playbackFacade.GetSavedStatesCount()
        });
    }

    [HttpPost("restore-state")]
    public IActionResult RestorePreviousState()
    {
        if (_playbackFacade.GetSavedStatesCount() == 0)
        {
            return NotFound(new
            {
                Message = "Немає збережених станів для відновлення."
            });
        }

        _playbackFacade.RestorePreviousState();

        return Ok(_playbackFacade.GetState());
    }

    [HttpGet("saved-states")]
    public IActionResult GetSavedStatesCount()
    {
        return Ok(new
        {
            Count = _playbackFacade.GetSavedStatesCount()
        });
    }

    [HttpDelete("saved-states")]
    public IActionResult ClearSavedStates()
    {
        _playbackFacade.ClearSavedStates();

        return Ok(new
        {
            Message = "Історію станів очищено."
        });
    }
}

public sealed class QueueRequest
{
    public List<long> TrackIds { get; set; } = [];
}

public sealed class VolumeRequest
{
    public double Volume { get; set; }
}

public sealed class ShuffleRequest
{
    public bool Enabled { get; set; }
}

public sealed class RepeatRequest
{
    public RepeatMode Mode { get; set; }
}