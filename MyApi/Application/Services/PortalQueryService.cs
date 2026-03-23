using Microsoft.EntityFrameworkCore;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;
using MyApi.Infrastructure.Persistence;

namespace MyApi.Application.Services;

public class PortalQueryService(
    PortalDbContext dbContext,
    IEntityMapper<Announcement, AnnouncementRequest, AnnouncementResponse> announcementMapper,
    IEntityMapper<QuickLink, QuickLinkRequest, QuickLinkResponse> quickLinkMapper,
    IEntityMapper<EventItem, EventItemRequest, EventItemResponse> eventMapper,
    IEntityMapper<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse> howDoIMapper,
    IEntityMapper<NewsArticle, NewsArticleRequest, NewsArticleResponse> newsMapper,
    IEntityMapper<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse> imageGalleryMapper,
    IEntityMapper<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse> videoGalleryMapper,
    IEntityMapper<DocumentItem, DocumentItemRequest, DocumentItemResponse> documentMapper,
    IEntityMapper<TemplateItem, TemplateItemRequest, TemplateItemResponse> templateMapper) : IPortalQueryService
{
    public async Task<PortalHomeResponse> GetHomeAsync(CancellationToken cancellationToken = default)
    {
        return new PortalHomeResponse
        {
            Announcements = (await dbContext.Announcements.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(announcementMapper.ToResponse),
            QuickLinks = (await dbContext.QuickLinks.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(quickLinkMapper.ToResponse),
            Events = (await dbContext.Events.OrderBy(x => x.EventDate).ThenBy(x => x.StartTime).ToListAsync(cancellationToken)).Select(eventMapper.ToResponse),
            HowDoI = (await dbContext.HowDoIItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(howDoIMapper.ToResponse),
            News = (await dbContext.NewsArticles.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(newsMapper.ToResponse),
            ImageGallery = (await dbContext.ImageGalleryItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(imageGalleryMapper.ToResponse),
            VideoGallery = (await dbContext.VideoGalleryItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(videoGalleryMapper.ToResponse),
            DocumentGallery = await dbContext.DocumentItems
                .OrderBy(x => x.Category)
                .ThenBy(x => x.SortOrder)
                .GroupBy(x => x.Category)
                .ToDictionaryAsync(x => x.Key, x => x.Select(documentMapper.ToResponse).ToList(), cancellationToken),
            TemplateGallery = await dbContext.TemplateItems
                .OrderBy(x => x.Category)
                .ThenBy(x => x.SortOrder)
                .GroupBy(x => x.Category)
                .ToDictionaryAsync(x => x.Key, x => x.Select(templateMapper.ToResponse).ToList(), cancellationToken)
        };
    }
}
