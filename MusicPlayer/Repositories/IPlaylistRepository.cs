
using MusicPlayer.Models;

namespace MusicPlayer.Repositories;

public interface IPlaylistRepository
{
    Task<IEnumerable<Playlist>> GetAllAsync();

    Task<Playlist?> GetByIdAsync(long id);

    Task<Playlist> AddAsync(Playlist playlist);

    Task UpdateAsync(Playlist playlist);

    Task DeleteAsync(long id);
}
