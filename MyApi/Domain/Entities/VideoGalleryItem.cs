using System.ComponentModel.DataAnnotations;
using MyApi.Domain.Common;

namespace MyApi.Domain.Entities;

public class VideoGalleryItem : IEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string VideoUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string ThumbnailUrl { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
