
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicPlayer.ViewModels;

public class AudioFileUploadViewModel
{
    [Required(ErrorMessage = "Please select an audio file.")]
    public IFormFile? File { get; set; }

    [Required(ErrorMessage = "Track title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Artist { get; set; }

    [StringLength(200)]
    public string? Album { get; set; }
}
