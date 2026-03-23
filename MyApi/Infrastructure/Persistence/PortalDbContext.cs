using Microsoft.EntityFrameworkCore;
using MyApi.Domain.Entities;

namespace MyApi.Infrastructure.Persistence;

public class PortalDbContext(DbContextOptions<PortalDbContext> options) : DbContext(options)
{
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
    public DbSet<QuickLink> QuickLinks => Set<QuickLink>();
    public DbSet<EventItem> Events => Set<EventItem>();
    public DbSet<HowDoIItem> HowDoIItems => Set<HowDoIItem>();
    public DbSet<ImageGalleryItem> ImageGalleryItems => Set<ImageGalleryItem>();
    public DbSet<VideoGalleryItem> VideoGalleryItems => Set<VideoGalleryItem>();
    public DbSet<DocumentItem> DocumentItems => Set<DocumentItem>();
    public DbSet<TemplateItem> TemplateItems => Set<TemplateItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.ToTable("Announcements");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => new { x.PublishedAt, x.SortOrder });
        });

        modelBuilder.Entity<NewsArticle>(entity =>
        {
            entity.ToTable("NewsArticles");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => new { x.PublishedAt, x.SortOrder });
        });

        modelBuilder.Entity<QuickLink>(entity =>
        {
            entity.ToTable("QuickLinks");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => x.SortOrder);
        });

        modelBuilder.Entity<EventItem>(entity =>
        {
            entity.ToTable("Events");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => new { x.EventDate, x.StartTime });
        });

        modelBuilder.Entity<HowDoIItem>(entity =>
        {
            entity.ToTable("HowDoIItems");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => new { x.IsHighlighted, x.SortOrder });
        });

        modelBuilder.Entity<ImageGalleryItem>(entity =>
        {
            entity.ToTable("ImageGalleryItems");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => x.SortOrder);
        });

        modelBuilder.Entity<VideoGalleryItem>(entity =>
        {
            entity.ToTable("VideoGalleryItems");
            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => x.SortOrder);
        });

        modelBuilder.Entity<DocumentItem>(entity =>
        {
            entity.ToTable("DocumentItems");
            entity.HasIndex(x => new { x.Category, x.SortOrder });
            entity.HasIndex(x => x.Title);
        });

        modelBuilder.Entity<TemplateItem>(entity =>
        {
            entity.ToTable("TemplateItems");
            entity.HasIndex(x => new { x.Category, x.SortOrder });
            entity.HasIndex(x => x.Title);
        });

        PortalSeedData.Apply(modelBuilder);
    }
}
