using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/video-gallery")]
public class VideoGalleryController(IContentService<VideoGalleryItem> service)
    : BaseCrudController<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse>(service)
{
    protected override VideoGalleryItem ToEntity(VideoGalleryItemRequest request) => request.ToEntity();
    protected override VideoGalleryItemResponse ToResponse(VideoGalleryItem entity) => entity.ToResponse();
    protected override void Apply(VideoGalleryItem entity, VideoGalleryItemRequest request) => entity.Apply(request);
}
