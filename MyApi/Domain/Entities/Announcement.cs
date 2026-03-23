using System.ComponentModel.DataAnnotations;
using MyApi.Domain.Common;

namespace MyApi.Domain.Entities;

public class Announcement : IEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string LinkUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string CallToActionText { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }
    public int SortOrder { get; set; }
}
