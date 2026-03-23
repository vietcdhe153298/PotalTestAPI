using System.ComponentModel.DataAnnotations;
using MyApi.Domain.Common;

namespace MyApi.Domain.Entities;

public class TemplateItem : IEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string FileUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string IconKey { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
