
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;

namespace MusicPlayer.Controllers;

[Route("audio")]
public class AudioController : Controller
{
    private readonly MusicPlayerDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public AudioController(
        MusicPlayerDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet("{trackId:long}")]
    public async Task<IActionResult> Stream(
        long trackId,
        CancellationToken cancellationToken)
    {
        var track = await _context.Tracks
            .Include(t => t.AudioFile)
            .FirstOrDefaultAsync(
                t => t.Id == trackId,
                cancellationToken);

        if (track?.AudioFile == null)
            return NotFound("Audio track was not found.");

        var storageRoot = Path.GetFullPath(
            Path.Combine(
                _environment.ContentRootPath,
                "Storage",
                "Music"));

        var relativePath = track.AudioFile.FilePath
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(
                _environment.ContentRootPath,
                relativePath));

        var storagePrefix = storageRoot
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(
                storagePrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Invalid audio file path.");
        }

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Audio file does not exist.");

        var contentType = GetContentType(
            track.AudioFile.Extension);

        return PhysicalFile(
            fullPath,
            contentType,
            enableRangeProcessing: true);
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".flac" => "audio/flac",
            ".aac" => "audio/aac",
            ".ogg" => "audio/ogg",
            _ => "application/octet-stream"
        };
    }
}
