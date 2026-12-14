namespace MusicPlayer.Services;

public interface IAudioFileService
{
    Task<AudioFileStorageResult> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativePath);
}