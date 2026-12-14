
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;
using MusicPlayer.Models;

namespace MusicPlayer.Repositories;

public class TrackRepository : ITrackRepository
{
    private readonly MusicPlayerDbContext _context;

    public TrackRepository(MusicPlayerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Track>> GetAllAsync()
    {
        return await _context.Tracks
            .Include(t => t.AudioFile)
            .OrderBy(t => t.Title)
            .ToListAsync();
    }

    public async Task<Track?> GetByIdAsync(long id)
    {
        return await _context.Tracks
            .Include(t => t.AudioFile)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Track> AddAsync(Track track)
    {
        _context.Tracks.Add(track);

        await _context.SaveChangesAsync();

        return track;
    }

    public async Task UpdateAsync(Track track)
    {
        _context.Tracks.Update(track);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var track = await _context.Tracks.FindAsync(id);

        if (track == null)
            return;

        _context.Tracks.Remove(track);

        await _context.SaveChangesAsync();
    }
}
