
using MusicPlayer.Models;
using TagFile = TagLib.File;

namespace MusicPlayer.Services;

public class AudioFileService : IAudioFileService
{
    private readonly IWebHostEnvironment _environment;

    private static readonly Dictionary<string, AudioFormat> SupportedFormats =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".mp3"] = AudioFormat.MP3,
            [".wav"] = AudioFormat.WAV,
            [".flac"] = AudioFormat.FLAC,
            [".aac"] = AudioFormat.AAC,
            [".ogg"] = AudioFormat.OGG
        };

    private const long MaxFileSize = 100 * 1024 * 1024;

    public AudioFileService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<AudioFileStorageResult> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Audio file is empty.");

        if (file.Length > MaxFileSize)
            throw new ArgumentException("Maximum file size is 100 MB.");

        var extension = Path.GetExtension(file.FileName);

        if (!SupportedFormats.TryGetValue(extension, out var format))
            throw new NotSupportedException("Unsupported audio format.");

        var storageDirectory = Path.Combine(
            _environment.ContentRootPath,
            "Storage",
            "Music");

        Directory.CreateDirectory(storageDirectory);

        var uniqueFileName =
            $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        var fullPath = Path.Combine(
            storageDirectory,
            uniqueFileName);

        await using (var stream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        try
        {
            using var audio = TagFile.Create(fullPath);

            return new AudioFileStorageResult
            {
                FileName = Path.GetFileName(file.FileName),
                RelativePath = Path.Combine(
                    "Storage",
                    "Music",
                    uniqueFileName).Replace('\\', '/'),
                Extension = extension.ToLowerInvariant(),
                SizeBytes = file.Length,
                Format = format,

                Duration = audio.Properties.Duration,
                Title = audio.Tag.Title,
                Artist = audio.Tag.FirstPerformer,
                Album = audio.Tag.Album
            };
        }
        catch
        {
            // Якщо метадані прочитати не вдалося,
            // файл усе одно можна імпортувати.
            return new AudioFileStorageResult
            {
                FileName = Path.GetFileName(file.FileName),
                RelativePath = Path.Combine(
                    "Storage",
                    "Music",
                    uniqueFileName).Replace('\\', '/'),
                Extension = extension.ToLowerInvariant(),
                SizeBytes = file.Length,
                Format = format,
                Duration = TimeSpan.Zero
            };
        }
    }

    public Task DeleteAsync(string relativePath)
    {
        var normalizedPath = relativePath.Replace(
            '/',
            Path.DirectorySeparatorChar);

        var storageRoot = Path.GetFullPath(
            Path.Combine(
                _environment.ContentRootPath,
                "Storage",
                "Music"));

        var fullPath = Path.GetFullPath(
            Path.Combine(
                _environment.ContentRootPath,
                normalizedPath));

        if (!fullPath.StartsWith(
            storageRoot + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid storage path.");
        }

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}
