using Microsoft.EntityFrameworkCore;
using MyApi.Domain.Entities;

namespace MyApi.Infrastructure.Persistence;

public static class PortalSeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Announcement>().HasData(
            new Announcement { Id = 1, Title = "New Learning System Is Live", Summary = "New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", LinkUrl = "/announcements/1", CallToActionText = "Read More", PublishedAt = new DateTime(2026, 3, 20, 8, 0, 0, DateTimeKind.Utc), SortOrder = 1 },
            new Announcement { Id = 2, Title = "Maintenance", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", LinkUrl = "/announcements/2", CallToActionText = "Read More", PublishedAt = new DateTime(2026, 3, 18, 8, 0, 0, DateTimeKind.Utc), SortOrder = 2 },
            new Announcement { Id = 3, Title = "Maintenance", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1517048676732-d65bc937f952", LinkUrl = "/announcements/3", CallToActionText = "Read More", PublishedAt = new DateTime(2026, 3, 16, 8, 0, 0, DateTimeKind.Utc), SortOrder = 3 },
            new Announcement { Id = 4, Title = "Maintenance", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1497366754035-f200968a6e72", LinkUrl = "/announcements/4", CallToActionText = "Read More", PublishedAt = new DateTime(2026, 3, 14, 8, 0, 0, DateTimeKind.Utc), SortOrder = 4 });

        modelBuilder.Entity<NewsArticle>().HasData(
            new NewsArticle { Id = 1, Title = "Tomorrow Healthy Check", Summary = "New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1505751172876-fa1923c5c528", LinkUrl = "/news/1", PublishedAt = new DateTime(2026, 3, 21, 8, 0, 0, DateTimeKind.Utc), SortOrder = 1 },
            new NewsArticle { Id = 2, Title = "Air conditioning is broken", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1450101499163-c8848c66ca85", LinkUrl = "/news/2", PublishedAt = new DateTime(2026, 3, 19, 8, 0, 0, DateTimeKind.Utc), SortOrder = 2 },
            new NewsArticle { Id = 3, Title = "Keep Running", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1517836357463-d25dfeac3438", LinkUrl = "/news/3", PublishedAt = new DateTime(2026, 3, 17, 8, 0, 0, DateTimeKind.Utc), SortOrder = 3 },
            new NewsArticle { Id = 4, Title = "Temperature above 37.3C need to report", Summary = "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", ImageUrl = "https://images.unsplash.com/photo-1584515933487-779824d29309", LinkUrl = "/news/4", PublishedAt = new DateTime(2026, 3, 15, 8, 0, 0, DateTimeKind.Utc), SortOrder = 4 });

        modelBuilder.Entity<QuickLink>().HasData(
            new QuickLink { Id = 1, Title = "HRMS", IconKey = "drop", LinkUrl = "/quick-links/hrms", SortOrder = 1 },
            new QuickLink { Id = 2, Title = "OrgChart", IconKey = "grid", LinkUrl = "/quick-links/orgchart", SortOrder = 2 },
            new QuickLink { Id = 3, Title = "Time Sheet", IconKey = "menu", LinkUrl = "/quick-links/time-sheet", SortOrder = 3 },
            new QuickLink { Id = 4, Title = "Global Sales", IconKey = "globe", LinkUrl = "/quick-links/global-sales", SortOrder = 4 },
            new QuickLink { Id = 5, Title = "Holiday", IconKey = "calendar", LinkUrl = "/quick-links/holiday", SortOrder = 5 },
            new QuickLink { Id = 6, Title = "Benefit", IconKey = "leaf", LinkUrl = "/quick-links/benefit", SortOrder = 6 },
            new QuickLink { Id = 7, Title = "Service Desk", IconKey = "building", LinkUrl = "/quick-links/service-desk", SortOrder = 7 },
            new QuickLink { Id = 8, Title = "Truck", IconKey = "truck", LinkUrl = "/quick-links/truck", SortOrder = 8 },
            new QuickLink { Id = 9, Title = "Idea", IconKey = "bulb", LinkUrl = "/quick-links/idea", SortOrder = 9 });

        modelBuilder.Entity<EventItem>().HasData(
            new EventItem { Id = 1, Title = "Register Portal", EventDate = new DateOnly(2026, 4, 1), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(11, 0), Location = "Main Hall", AccentColorHex = "#7CCB96", SortOrder = 1 },
            new EventItem { Id = 2, Title = "Maintenance", EventDate = new DateOnly(2026, 4, 2), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(11, 0), Location = "Factory A", AccentColorHex = "#8AD0CA", SortOrder = 2 },
            new EventItem { Id = 3, Title = "Maintenance", EventDate = new DateOnly(2026, 4, 3), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(11, 0), Location = "Factory B", AccentColorHex = "#B3E5CF", SortOrder = 3 },
            new EventItem { Id = 4, Title = "Maintenance", EventDate = new DateOnly(2026, 4, 4), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(11, 0), Location = "Training Room", AccentColorHex = "#D3EFE4", SortOrder = 4 });

        modelBuilder.Entity<HowDoIItem>().HasData(
            new HowDoIItem { Id = 1, Title = "Find Question", LinkUrl = "/help/1", IsHighlighted = false, SortOrder = 1 },
            new HowDoIItem { Id = 2, Title = "Learn login user email", LinkUrl = "/help/2", IsHighlighted = false, SortOrder = 2 },
            new HowDoIItem { Id = 3, Title = "Learn user profile", LinkUrl = "/help/3", IsHighlighted = false, SortOrder = 3 },
            new HowDoIItem { Id = 4, Title = "Customize dashboard: Bulk dashboard", LinkUrl = "/help/4", IsHighlighted = true, SortOrder = 4 },
            new HowDoIItem { Id = 5, Title = "Learn open ticket if email", LinkUrl = "/help/5", IsHighlighted = false, SortOrder = 5 },
            new HowDoIItem { Id = 6, Title = "Learn open ticket if name", LinkUrl = "/help/6", IsHighlighted = false, SortOrder = 6 },
            new HowDoIItem { Id = 7, Title = "Learn open ticket if email", LinkUrl = "/help/7", IsHighlighted = false, SortOrder = 7 },
            new HowDoIItem { Id = 8, Title = "Learn question or email", LinkUrl = "/help/8", IsHighlighted = false, SortOrder = 8 },
            new HowDoIItem { Id = 9, Title = "Learn any question or email", LinkUrl = "/help/9", IsHighlighted = false, SortOrder = 9 });

        modelBuilder.Entity<ImageGalleryItem>().HasData(
            new ImageGalleryItem { Id = 1, Title = "Image 1", ImageUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", ThumbnailUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", SortOrder = 1 },
            new ImageGalleryItem { Id = 2, Title = "Image 2", ImageUrl = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", ThumbnailUrl = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", SortOrder = 2 },
            new ImageGalleryItem { Id = 3, Title = "Image 3", ImageUrl = "https://images.unsplash.com/photo-1517048676732-d65bc937f952", ThumbnailUrl = "https://images.unsplash.com/photo-1517048676732-d65bc937f952", SortOrder = 3 },
            new ImageGalleryItem { Id = 4, Title = "Image 4", ImageUrl = "https://images.unsplash.com/photo-1497366754035-f200968a6e72", ThumbnailUrl = "https://images.unsplash.com/photo-1497366754035-f200968a6e72", SortOrder = 4 });

        modelBuilder.Entity<VideoGalleryItem>().HasData(
            new VideoGalleryItem { Id = 1, Title = "Video 1", VideoUrl = "https://example.com/videos/1", ThumbnailUrl = "https://images.unsplash.com/photo-1492691527719-9d1e07e534b4", SortOrder = 1 },
            new VideoGalleryItem { Id = 2, Title = "Video 2", VideoUrl = "https://example.com/videos/2", ThumbnailUrl = "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429", SortOrder = 2 },
            new VideoGalleryItem { Id = 3, Title = "Video 3", VideoUrl = "https://example.com/videos/3", ThumbnailUrl = "https://images.unsplash.com/photo-1516321497487-e288fb19713f", SortOrder = 3 },
            new VideoGalleryItem { Id = 4, Title = "Video 4", VideoUrl = "https://example.com/videos/4", ThumbnailUrl = "https://images.unsplash.com/photo-1498050108023-c5249f4df085", SortOrder = 4 });

        modelBuilder.Entity<DocumentItem>().HasData(
            new DocumentItem { Id = 1, Category = "Policy", Title = "Policy 1", FileUrl = "/documents/policy-1.pdf", IconKey = "policy", SortOrder = 1 },
            new DocumentItem { Id = 2, Category = "Policy", Title = "Policy 2", FileUrl = "/documents/policy-2.pdf", IconKey = "policy", SortOrder = 2 },
            new DocumentItem { Id = 3, Category = "Policy", Title = "Policy 4", FileUrl = "/documents/policy-4.pdf", IconKey = "policy", SortOrder = 3 },
            new DocumentItem { Id = 4, Category = "Policy", Title = "Policy 5", FileUrl = "/documents/policy-5.pdf", IconKey = "policy", SortOrder = 4 },
            new DocumentItem { Id = 5, Category = "SOP", Title = "Shared Script", FileUrl = "/documents/shared-script.pdf", IconKey = "sop", SortOrder = 1 },
            new DocumentItem { Id = 6, Category = "SOP", Title = "App Introduction", FileUrl = "/documents/app-introduction.pdf", IconKey = "sop", SortOrder = 2 },
            new DocumentItem { Id = 7, Category = "SOP", Title = "Incident", FileUrl = "/documents/incident.pdf", IconKey = "sop", SortOrder = 3 },
            new DocumentItem { Id = 8, Category = "SOP", Title = "Training", FileUrl = "/documents/training.pdf", IconKey = "sop", SortOrder = 4 });

        modelBuilder.Entity<TemplateItem>().HasData(
            new TemplateItem { Id = 1, Category = "Corporate Template", Title = "Template 1", FileUrl = "/templates/template-1.pptx", IconKey = "template", SortOrder = 1 },
            new TemplateItem { Id = 2, Category = "Corporate Template", Title = "Template 2", FileUrl = "/templates/template-2.pptx", IconKey = "template", SortOrder = 2 },
            new TemplateItem { Id = 3, Category = "Corporate Template", Title = "Template 3", FileUrl = "/templates/template-3.pptx", IconKey = "template", SortOrder = 3 },
            new TemplateItem { Id = 4, Category = "Report", Title = "Report 1", FileUrl = "/reports/report-1.xlsx", IconKey = "report", SortOrder = 1 },
            new TemplateItem { Id = 5, Category = "Report", Title = "Report 2", FileUrl = "/reports/report-2.xlsx", IconKey = "report", SortOrder = 2 },
            new TemplateItem { Id = 6, Category = "Report", Title = "Report 3", FileUrl = "/reports/report-3.xlsx", IconKey = "report", SortOrder = 3 },
            new TemplateItem { Id = 7, Category = "Slider", Title = "Template 1", FileUrl = "/sliders/slider-1.pptx", IconKey = "slider", SortOrder = 1 },
            new TemplateItem { Id = 8, Category = "Slider", Title = "Template 2", FileUrl = "/sliders/slider-2.pptx", IconKey = "slider", SortOrder = 2 },
            new TemplateItem { Id = 9, Category = "Slider", Title = "Template 3", FileUrl = "/sliders/slider-3.pptx", IconKey = "slider", SortOrder = 3 });
    }
}
