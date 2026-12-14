
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;
using MusicPlayer.Models;

namespace MusicPlayer.Repositories;

public class PlaylistRepository : IPlaylistRepository
{
    private readonly MusicPlayerDbContext _context;

    public PlaylistRepository(MusicPlayerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Playlist>> GetAllAsync()
    {
        return await _context.Playlists
            .Include(p => p.PlaylistTracks)
                .ThenInclude(pt => pt.Track)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Playlist?> GetByIdAsync(long id)
    {
        return await _context.Playlists
            .Include(p => p.PlaylistTracks)
                .ThenInclude(pt => pt.Track)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Playlist> AddAsync(Playlist playlist)
    {
        _context.Playlists.Add(playlist);

        await _context.SaveChangesAsync();

        return playlist;
    }

    public async Task UpdateAsync(Playlist playlist)
    {
        _context.Playlists.Update(playlist);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var playlist = await _context.Playlists.FindAsync(id);

        if (playlist == null)
            return;

        _context.Playlists.Remove(playlist);

        await _context.SaveChangesAsync();
    }
}
