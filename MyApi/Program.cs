using Microsoft.EntityFrameworkCore;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Application.Services;
using MyApi.Domain.Entities;
using MyApi.Infrastructure.Persistence;
using MyApi.Infrastructure.Repositories;
using MyApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PortalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PortalDb")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(IContentService<>), typeof(ContentService<>));
builder.Services.AddScoped<IPortalQueryService, PortalQueryService>();
builder.Services.AddScoped<IEntityMapper<Announcement, AnnouncementRequest, AnnouncementResponse>, AnnouncementMapper>();
builder.Services.AddScoped<IEntityMapper<NewsArticle, NewsArticleRequest, NewsArticleResponse>, NewsArticleMapper>();
builder.Services.AddScoped<IEntityMapper<QuickLink, QuickLinkRequest, QuickLinkResponse>, QuickLinkMapper>();
builder.Services.AddScoped<IEntityMapper<EventItem, EventItemRequest, EventItemResponse>, EventItemMapper>();
builder.Services.AddScoped<IEntityMapper<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse>, HowDoIItemMapper>();
builder.Services.AddScoped<IEntityMapper<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse>, ImageGalleryItemMapper>();
builder.Services.AddScoped<IEntityMapper<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse>, VideoGalleryItemMapper>();
builder.Services.AddScoped<IEntityMapper<DocumentItem, DocumentItemRequest, DocumentItemResponse>, DocumentItemMapper>();
builder.Services.AddScoped<IEntityMapper<TemplateItem, TemplateItemRequest, TemplateItemResponse>, TemplateItemMapper>();

var app = builder.Build();

app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PortalDbContext>();
    await db.Database.MigrateAsync();
}

app.MapControllers();

app.Run();
