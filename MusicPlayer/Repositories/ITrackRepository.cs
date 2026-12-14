
using MusicPlayer.Models;

namespace MusicPlayer.Repositories;

public interface ITrackRepository
{
    Task<IEnumerable<Track>> GetAllAsync();

    Task<Track?> GetByIdAsync(long id);

    Task<Track> AddAsync(Track track);

    Task UpdateAsync(Track track);

    Task DeleteAsync(long id);
}
