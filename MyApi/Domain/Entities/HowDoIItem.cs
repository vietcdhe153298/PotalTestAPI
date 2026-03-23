using System.ComponentModel.DataAnnotations;
using MyApi.Domain.Common;

namespace MyApi.Domain.Entities;

public class HowDoIItem : IEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string LinkUrl { get; set; } = string.Empty;

    public bool IsHighlighted { get; set; }
    public int SortOrder { get; set; }
}
