using Microsoft.EntityFrameworkCore;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Infrastructure.Persistence;

namespace MyApi.Application.Services;

public class PortalQueryService(PortalDbContext dbContext) : IPortalQueryService
{
    public async Task<PortalHomeResponse> GetHomeAsync(CancellationToken cancellationToken = default)
    {
        return new PortalHomeResponse
        {
            Announcements = (await dbContext.Announcements.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            QuickLinks = (await dbContext.QuickLinks.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            Events = (await dbContext.Events.OrderBy(x => x.EventDate).ThenBy(x => x.StartTime).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            HowDoI = (await dbContext.HowDoIItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            News = (await dbContext.NewsArticles.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            ImageGallery = (await dbContext.ImageGalleryItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            VideoGallery = (await dbContext.VideoGalleryItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)).Select(x => x.ToResponse()),
            DocumentGallery = await dbContext.DocumentItems
                .OrderBy(x => x.Category)
                .ThenBy(x => x.SortOrder)
                .GroupBy(x => x.Category)
                .ToDictionaryAsync(x => x.Key, x => x.Select(item => item.ToResponse()).ToList(), cancellationToken),
            TemplateGallery = await dbContext.TemplateItems
                .OrderBy(x => x.Category)
                .ThenBy(x => x.SortOrder)
                .GroupBy(x => x.Category)
                .ToDictionaryAsync(x => x.Key, x => x.Select(item => item.ToResponse()).ToList(), cancellationToken)
        };
    }
}
