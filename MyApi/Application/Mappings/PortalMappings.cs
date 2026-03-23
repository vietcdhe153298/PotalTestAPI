using MyApi.Application.Contracts;
using MyApi.Domain.Entities;

namespace MyApi.Application.Mappings;

public static class PortalMappings
{
    public static AnnouncementResponse ToResponse(this Announcement entity) => new()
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

    public static Announcement ToEntity(this AnnouncementRequest request) => new()
    {
        Title = request.Title,
        Summary = request.Summary,
        ImageUrl = request.ImageUrl,
        LinkUrl = request.LinkUrl,
        CallToActionText = request.CallToActionText,
        PublishedAt = request.PublishedAt,
        SortOrder = request.SortOrder
    };

    public static void Apply(this Announcement entity, AnnouncementRequest request)
    {
        entity.Title = request.Title;
        entity.Summary = request.Summary;
        entity.ImageUrl = request.ImageUrl;
        entity.LinkUrl = request.LinkUrl;
        entity.CallToActionText = request.CallToActionText;
        entity.PublishedAt = request.PublishedAt;
        entity.SortOrder = request.SortOrder;
    }

    public static NewsArticleResponse ToResponse(this NewsArticle entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Summary = entity.Summary,
        ImageUrl = entity.ImageUrl,
        LinkUrl = entity.LinkUrl,
        PublishedAt = entity.PublishedAt,
        SortOrder = entity.SortOrder
    };

    public static NewsArticle ToEntity(this NewsArticleRequest request) => new()
    {
        Title = request.Title,
        Summary = request.Summary,
        ImageUrl = request.ImageUrl,
        LinkUrl = request.LinkUrl,
        PublishedAt = request.PublishedAt,
        SortOrder = request.SortOrder
    };

    public static void Apply(this NewsArticle entity, NewsArticleRequest request)
    {
        entity.Title = request.Title;
        entity.Summary = request.Summary;
        entity.ImageUrl = request.ImageUrl;
        entity.LinkUrl = request.LinkUrl;
        entity.PublishedAt = request.PublishedAt;
        entity.SortOrder = request.SortOrder;
    }

    public static QuickLinkResponse ToResponse(this QuickLink entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        IconKey = entity.IconKey,
        LinkUrl = entity.LinkUrl,
        SortOrder = entity.SortOrder
    };

    public static QuickLink ToEntity(this QuickLinkRequest request) => new()
    {
        Title = request.Title,
        IconKey = request.IconKey,
        LinkUrl = request.LinkUrl,
        SortOrder = request.SortOrder
    };

    public static void Apply(this QuickLink entity, QuickLinkRequest request)
    {
        entity.Title = request.Title;
        entity.IconKey = request.IconKey;
        entity.LinkUrl = request.LinkUrl;
        entity.SortOrder = request.SortOrder;
    }

    public static EventItemResponse ToResponse(this EventItem entity) => new()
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

    public static EventItem ToEntity(this EventItemRequest request) => new()
    {
        Title = request.Title,
        EventDate = request.EventDate,
        StartTime = request.StartTime,
        EndTime = request.EndTime,
        Location = request.Location,
        AccentColorHex = request.AccentColorHex,
        SortOrder = request.SortOrder
    };

    public static void Apply(this EventItem entity, EventItemRequest request)
    {
        entity.Title = request.Title;
        entity.EventDate = request.EventDate;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        entity.Location = request.Location;
        entity.AccentColorHex = request.AccentColorHex;
        entity.SortOrder = request.SortOrder;
    }

    public static HowDoIItemResponse ToResponse(this HowDoIItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        LinkUrl = entity.LinkUrl,
        IsHighlighted = entity.IsHighlighted,
        SortOrder = entity.SortOrder
    };

    public static HowDoIItem ToEntity(this HowDoIItemRequest request) => new()
    {
        Title = request.Title,
        LinkUrl = request.LinkUrl,
        IsHighlighted = request.IsHighlighted,
        SortOrder = request.SortOrder
    };

    public static void Apply(this HowDoIItem entity, HowDoIItemRequest request)
    {
        entity.Title = request.Title;
        entity.LinkUrl = request.LinkUrl;
        entity.IsHighlighted = request.IsHighlighted;
        entity.SortOrder = request.SortOrder;
    }

    public static ImageGalleryItemResponse ToResponse(this ImageGalleryItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        ImageUrl = entity.ImageUrl,
        ThumbnailUrl = entity.ThumbnailUrl,
        SortOrder = entity.SortOrder
    };

    public static ImageGalleryItem ToEntity(this ImageGalleryItemRequest request) => new()
    {
        Title = request.Title,
        ImageUrl = request.ImageUrl,
        ThumbnailUrl = request.ThumbnailUrl,
        SortOrder = request.SortOrder
    };

    public static void Apply(this ImageGalleryItem entity, ImageGalleryItemRequest request)
    {
        entity.Title = request.Title;
        entity.ImageUrl = request.ImageUrl;
        entity.ThumbnailUrl = request.ThumbnailUrl;
        entity.SortOrder = request.SortOrder;
    }

    public static VideoGalleryItemResponse ToResponse(this VideoGalleryItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        VideoUrl = entity.VideoUrl,
        ThumbnailUrl = entity.ThumbnailUrl,
        SortOrder = entity.SortOrder
    };

    public static VideoGalleryItem ToEntity(this VideoGalleryItemRequest request) => new()
    {
        Title = request.Title,
        VideoUrl = request.VideoUrl,
        ThumbnailUrl = request.ThumbnailUrl,
        SortOrder = request.SortOrder
    };

    public static void Apply(this VideoGalleryItem entity, VideoGalleryItemRequest request)
    {
        entity.Title = request.Title;
        entity.VideoUrl = request.VideoUrl;
        entity.ThumbnailUrl = request.ThumbnailUrl;
        entity.SortOrder = request.SortOrder;
    }

    public static DocumentItemResponse ToResponse(this DocumentItem entity) => new()
    {
        Id = entity.Id,
        Category = entity.Category,
        Title = entity.Title,
        FileUrl = entity.FileUrl,
        IconKey = entity.IconKey,
        SortOrder = entity.SortOrder
    };

    public static DocumentItem ToEntity(this DocumentItemRequest request) => new()
    {
        Category = request.Category,
        Title = request.Title,
        FileUrl = request.FileUrl,
        IconKey = request.IconKey,
        SortOrder = request.SortOrder
    };

    public static void Apply(this DocumentItem entity, DocumentItemRequest request)
    {
        entity.Category = request.Category;
        entity.Title = request.Title;
        entity.FileUrl = request.FileUrl;
        entity.IconKey = request.IconKey;
        entity.SortOrder = request.SortOrder;
    }

    public static TemplateItemResponse ToResponse(this TemplateItem entity) => new()
    {
        Id = entity.Id,
        Category = entity.Category,
        Title = entity.Title,
        FileUrl = entity.FileUrl,
        IconKey = entity.IconKey,
        SortOrder = entity.SortOrder
    };

    public static TemplateItem ToEntity(this TemplateItemRequest request) => new()
    {
        Category = request.Category,
        Title = request.Title,
        FileUrl = request.FileUrl,
        IconKey = request.IconKey,
        SortOrder = request.SortOrder
    };

    public static void Apply(this TemplateItem entity, TemplateItemRequest request)
    {
        entity.Category = request.Category;
        entity.Title = request.Title;
        entity.FileUrl = request.FileUrl;
        entity.IconKey = request.IconKey;
        entity.SortOrder = request.SortOrder;
    }
}
