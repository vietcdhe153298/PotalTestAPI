using System.ComponentModel.DataAnnotations;
using MyApi.Domain.Common;

namespace MyApi.Domain.Entities;

public class EventItem : IEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public DateOnly EventDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    [Required]
    [MaxLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AccentColorHex { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
