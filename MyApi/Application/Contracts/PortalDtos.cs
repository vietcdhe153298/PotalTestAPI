using System.ComponentModel.DataAnnotations;

namespace MyApi.Application.Contracts;

public class AnnouncementRequest
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(1000)] public string Summary { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ImageUrl { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string LinkUrl { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string CallToActionText { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public int SortOrder { get; set; }
}

public class AnnouncementResponse : AnnouncementRequest
{
    public int Id { get; set; }
}

public class NewsArticleRequest
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(1000)] public string Summary { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ImageUrl { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string LinkUrl { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public int SortOrder { get; set; }
}

public class NewsArticleResponse : NewsArticleRequest
{
    public int Id { get; set; }
}

public class QuickLinkRequest
{
    [Required, MaxLength(100)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string IconKey { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string LinkUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class QuickLinkResponse : QuickLinkRequest
{
    public int Id { get; set; }
}

public class EventItemRequest
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    public DateOnly EventDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    [Required, MaxLength(150)] public string Location { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string AccentColorHex { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class EventItemResponse : EventItemRequest
{
    public int Id { get; set; }
}

public class HowDoIItemRequest
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(300)] public string LinkUrl { get; set; } = string.Empty;
    public bool IsHighlighted { get; set; }
    public int SortOrder { get; set; }
}

public class HowDoIItemResponse : HowDoIItemRequest
{
    public int Id { get; set; }
}

public class ImageGalleryItemRequest
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ImageUrl { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ThumbnailUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class ImageGalleryItemResponse : ImageGalleryItemRequest
{
    public int Id { get; set; }
}

public class VideoGalleryItemRequest
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string VideoUrl { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ThumbnailUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class VideoGalleryItemResponse : VideoGalleryItemRequest
{
    public int Id { get; set; }
}

public class DocumentItemRequest
{
    [Required, MaxLength(100)] public string Category { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string FileUrl { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string IconKey { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class DocumentItemResponse : DocumentItemRequest
{
    public int Id { get; set; }
}

public class TemplateItemRequest
{
    [Required, MaxLength(100)] public string Category { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string FileUrl { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string IconKey { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class TemplateItemResponse : TemplateItemRequest
{
    public int Id { get; set; }
}

public class PortalHomeResponse
{
    public IEnumerable<AnnouncementResponse> Announcements { get; set; } = [];
    public IEnumerable<QuickLinkResponse> QuickLinks { get; set; } = [];
    public IEnumerable<EventItemResponse> Events { get; set; } = [];
    public IEnumerable<HowDoIItemResponse> HowDoI { get; set; } = [];
    public IEnumerable<NewsArticleResponse> News { get; set; } = [];
    public IEnumerable<ImageGalleryItemResponse> ImageGallery { get; set; } = [];
    public IEnumerable<VideoGalleryItemResponse> VideoGallery { get; set; } = [];
    public IDictionary<string, List<DocumentItemResponse>> DocumentGallery { get; set; } = new Dictionary<string, List<DocumentItemResponse>>();
    public IDictionary<string, List<TemplateItemResponse>> TemplateGallery { get; set; } = new Dictionary<string, List<TemplateItemResponse>>();
}
