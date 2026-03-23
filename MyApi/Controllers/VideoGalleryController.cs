using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/video-gallery")]
public class VideoGalleryController(
    IContentService<VideoGalleryItem> service,
    IEntityMapper<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse> mapper)
    : BaseEntityController<VideoGalleryItem, VideoGalleryItemRequest, VideoGalleryItemResponse>(service, mapper);
