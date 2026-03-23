using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/image-gallery")]
public class ImageGalleryController(
    IContentService<ImageGalleryItem> service,
    IEntityMapper<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse> mapper)
    : BaseEntityController<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse>(service, mapper);
