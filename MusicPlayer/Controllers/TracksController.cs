
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;
using MusicPlayer.Models;
using MusicPlayer.Repositories;
using MusicPlayer.Services;
using MusicPlayer.ViewModels;

namespace MusicPlayer.Controllers;

public class TracksController : Controller
{
    private readonly ITrackRepository _trackRepository;
    private readonly IAudioFileService _audioFileService;
    private readonly MusicPlayerDbContext _context;

    public TracksController(
        ITrackRepository trackRepository,
        IAudioFileService audioFileService,
        MusicPlayerDbContext context)
    {
        _trackRepository = trackRepository;
        _audioFileService = audioFileService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tracks = await _trackRepository.GetAllAsync();

        return View(tracks);
    }

    public async Task<IActionResult> Details(long id)
    {
        var track = await _trackRepository.GetByIdAsync(id);

        if (track == null)
            return NotFound();

        return View(track);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Track track)
    {
        if (!ModelState.IsValid)
            return View(track);

        await _trackRepository.AddAsync(track);

        return RedirectToAction(nameof(Index));
    }

    // Import audio file
    [HttpGet]
    public IActionResult Import()
    {
        return View(new AudioFileUploadViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(105 * 1024 * 1024)]
    public async Task<IActionResult> Import(
        AudioFileUploadViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        string? savedRelativePath = null;

        try
        {
            var storageResult = await _audioFileService.SaveAsync(
                model.File!,
                cancellationToken);

            savedRelativePath = storageResult.RelativePath;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);


            var track = new Track
            {
                Title = !string.IsNullOrWhiteSpace(model.Title)
                    ? model.Title.Trim()
                    : storageResult.Title ?? Path.GetFileNameWithoutExtension(
                        storageResult.FileName),

                Artist = !string.IsNullOrWhiteSpace(model.Artist)
                    ? model.Artist.Trim()
                    : storageResult.Artist,

                Album = !string.IsNullOrWhiteSpace(model.Album)
                    ? model.Album.Trim()
                    : storageResult.Album,

                Duration = storageResult.Duration,

                AudioFile = new AudioFile
                {
                    FileName = storageResult.FileName,
                    FilePath = storageResult.RelativePath,
                    Extension = storageResult.Extension,
                    SizeBytes = storageResult.SizeBytes,
                    Format = storageResult.Format
                }
            };


            _context.Tracks.Add(track);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            if (!string.IsNullOrEmpty(savedRelativePath))
            {
                try
                {
                    await _audioFileService.DeleteAsync(savedRelativePath);
                }
                catch
                {
                    // Cleanup failure is handled separately.
                }
            }

            ModelState.AddModelError(
                string.Empty,
                $"Audio import failed: {ex.Message}");

            return View(model);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var track = await _trackRepository.GetByIdAsync(id);

        if (track == null)
            return NotFound();

        return View(track);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var track = await _trackRepository.GetByIdAsync(id);

        if (track == null)
            return NotFound();

        if (track.AudioFile != null)
        {
            await _audioFileService.DeleteAsync(
                track.AudioFile.FilePath);
        }

        await _trackRepository.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}
