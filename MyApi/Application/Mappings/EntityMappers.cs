using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Application.Mappings;

public class AnnouncementMapper : IEntityMapper<Announcement, AnnouncementRequest, AnnouncementResponse>
{
    public Announcement ToEntity(AnnouncementRequest request) => new()
    {
        Title = request.Title,
        Summary = request.Summary,
        ImageUrl = request.ImageUrl,
        LinkUrl = request.LinkUrl,
        CallToActionText = request.CallToActionText,
        PublishedAt = request.PublishedAt,
        SortOrder = request.SortOrder
    };

    public AnnouncementResponse ToResponse(Announcement entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Summary = entity.Summary,
        ImageUrl = entity.ImageUrl,
        LinkUrl = entity.LinkUrl,
        CallToActionText = entity.CallToActionText,
        PublishedAt = entity.PublishedAt,
        SortOrder = entity.SortOrder
    };

    public void Apply(Announcement entity, AnnouncementRequest request)
    {
        entity.Title = request.Title;
        entity.Summary = request.Summary;
        entity.ImageUrl = request.ImageUrl;
        entity.LinkUrl = request.LinkUrl;
        entity.CallToActionText = request.CallToActionText;
        entity.PublishedAt = request.PublishedAt;
        entity.SortOrder = request.SortOrder;
    }
}

public class NewsArticleMapper : IEntityMapper<NewsArticle, NewsArticleRequest, NewsArticleResponse>
{
    public NewsArticle ToEntity(NewsArticleRequest request) => new()
    {
        Title = request.Title,
        Summary = request.Summary,
        ImageUrl = request.ImageUrl,
        LinkUrl = request.LinkUrl,
        PublishedAt = request.PublishedAt,
        SortOrder = request.SortOrder
    };

    public NewsArticleResponse ToResponse(NewsArticle entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Summary = entity.Summary,
        ImageUrl = entity.ImageUrl,
        LinkUrl = entity.LinkUrl,
        PublishedAt = entity.PublishedAt,
        SortOrder = entity.SortOrder
    };

    public void Apply(NewsArticle entity, NewsArticleRequest request)
    {
        entity.Title = request.Title;
        entity.Summary = request.Summary;
        entity.ImageUrl = request.ImageUrl;
        entity.LinkUrl = request.LinkUrl;
        entity.PublishedAt = request.PublishedAt;
        entity.SortOrder = request.SortOrder;
    }
}

public class QuickLinkMapper : IEntityMapper<QuickLink, QuickLinkRequest, QuickLinkResponse>
{
    public QuickLink ToEntity(QuickLinkRequest request) => new()
    {
        Title = request.Title,
        IconKey = request.IconKey,
        LinkUrl = request.LinkUrl,
        SortOrder = request.SortOrder
    };

    public QuickLinkResponse ToResponse(QuickLink entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        IconKey = entity.IconKey,
        LinkUrl = entity.LinkUrl,
        SortOrder = entity.SortOrder
    };

    public void Apply(QuickLink entity, QuickLinkRequest request)
    {
        entity.Title = request.Title;
        entity.IconKey = request.IconKey;
        entity.LinkUrl = request.LinkUrl;
        entity.SortOrder = request.SortOrder;
    }
}

public class EventItemMapper : IEntityMapper<EventItem, EventItemRequest, EventItemResponse>
{
    public EventItem ToEntity(EventItemRequest request) => new()
    {
        Title = request.Title,
        EventDate = request.EventDate,
        StartTime = request.StartTime,
        EndTime = request.EndTime,
        Location = request.Location,
        AccentColorHex = request.AccentColorHex,
        SortOrder = request.SortOrder
    };

    public EventItemResponse ToResponse(EventItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        EventDate = entity.EventDate,
        StartTime = entity.StartTime,
        EndTime = entity.EndTime,
        Location = entity.Location,
        AccentColorHex = entity.AccentColorHex,
        SortOrder = entity.SortOrder
    };

    public void Apply(EventItem entity, EventItemRequest request)
    {
        entity.Title = request.Title;
        entity.EventDate = request.EventDate;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        entity.Location = request.Location;
        entity.AccentColorHex = request.AccentColorHex;
        entity.SortOrder = request.SortOrder;
    }
}

public class HowDoIItemMapper : IEntityMapper<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse>
{
    public HowDoIItem ToEntity(HowDoIItemRequest request) => new()
    {
        Title = request.Title,
        LinkUrl = request.LinkUrl,
        IsHighlighted = request.IsHighlighted,
        SortOrder = request.SortOrder
    };

    public HowDoIItemResponse ToResponse(HowDoIItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        LinkUrl = entity.LinkUrl,
        IsHighlighted = entity.IsHighlighted,
        SortOrder = entity.SortOrder
    };

    public void Apply(HowDoIItem entity, HowDoIItemRequest request)
    {
        entity.Title = request.Title;
        entity.LinkUrl = request.LinkUrl;
        entity.IsHighlighted = request.IsHighlighted;
        entity.SortOrder = request.SortOrder;
    }
}

public class ImageGalleryItemMapper : IEntityMapper<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse>
{
    public ImageGalleryItem ToEntity(ImageGalleryItemRequest request) => new()
    {
        Title = request.Title,
        ImageUrl = request.ImageUrl,
        ThumbnailUrl = request.ThumbnailUrl,
        SortOrder = request.SortOrder
    };

    public ImageGalleryItemResponse ToResponse(ImageGalleryItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        ImageUrl = entity.ImageUrl,
        ThumbnailUrl = entity.ThumbnailUrl,
        SortOrder = entity.SortOrder
    };

    public void Apply(ImageGalleryItem entity, ImageGalleryItemRequest request)
    {
        entity.Title = request.Title;
        entity.ImageUrl = request.ImageUrl;
        entity.ThumbnailUrl = request.ThumbnailUrl;
        entity.SortOrder = request.SortOrder;
    }
}

public class VideoGalleryItemMapper : IEntityMapper<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse>
{
    public VideoGalleryItem ToEntity(VideoGalleryItemRequest request) => new()
    {
        Title = request.Title,
        VideoUrl = request.VideoUrl,
        ThumbnailUrl = request.ThumbnailUrl,
        SortOrder = request.SortOrder
    };

    public VideoGalleryItemResponse ToResponse(VideoGalleryItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        VideoUrl = entity.VideoUrl,
        ThumbnailUrl = entity.ThumbnailUrl,
        SortOrder = entity.SortOrder
    };

    public void Apply(VideoGalleryItem entity, VideoGalleryItemRequest request)
    {
        entity.Title = request.Title;
        entity.VideoUrl = request.VideoUrl;
        entity.ThumbnailUrl = request.ThumbnailUrl;
        entity.SortOrder = request.SortOrder;
    }
}

public class DocumentItemMapper : IEntityMapper<DocumentItem, DocumentItemRequest, DocumentItemResponse>
{
    public DocumentItem ToEntity(DocumentItemRequest request) => new()
    {
        Category = request.Category,
        Title = request.Title,
        FileUrl = request.FileUrl,
        IconKey = request.IconKey,
        SortOrder = request.SortOrder
    };

    public DocumentItemResponse ToResponse(DocumentItem entity) => new()
    {
        Id = entity.Id,
        Category = entity.Category,
        Title = entity.Title,
        FileUrl = entity.FileUrl,
        IconKey = entity.IconKey,
        SortOrder = entity.SortOrder
    };

    public void Apply(DocumentItem entity, DocumentItemRequest request)
    {
        entity.Category = request.Category;
        entity.Title = request.Title;
        entity.FileUrl = request.FileUrl;
        entity.IconKey = request.IconKey;
        entity.SortOrder = request.SortOrder;
    }
}

public class TemplateItemMapper : IEntityMapper<TemplateItem, TemplateItemRequest, TemplateItemResponse>
{
    public TemplateItem ToEntity(TemplateItemRequest request) => new()
    {
        Category = request.Category,
        Title = request.Title,
        FileUrl = request.FileUrl,
        IconKey = request.IconKey,
        SortOrder = request.SortOrder
    };

    public TemplateItemResponse ToResponse(TemplateItem entity) => new()
    {
        Id = entity.Id,
        Category = entity.Category,
        Title = entity.Title,
        FileUrl = entity.FileUrl,
        IconKey = entity.IconKey,
        SortOrder = entity.SortOrder
    };

    public void Apply(TemplateItem entity, TemplateItemRequest request)
    {
        entity.Category = request.Category;
        entity.Title = request.Title;
        entity.FileUrl = request.FileUrl;
        entity.IconKey = request.IconKey;
        entity.SortOrder = request.SortOrder;
    }
}
