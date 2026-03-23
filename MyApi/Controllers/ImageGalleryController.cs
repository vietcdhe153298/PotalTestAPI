using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/image-gallery")]
public class ImageGalleryController(IContentService<ImageGalleryItem> service)
    : BaseCrudController<ImageGalleryItem, ImageGalleryItemRequest, ImageGalleryItemResponse>(service)
{
    protected override ImageGalleryItem ToEntity(ImageGalleryItemRequest request) => request.ToEntity();
    protected override ImageGalleryItemResponse ToResponse(ImageGalleryItem entity) => entity.ToResponse();
    protected override void Apply(ImageGalleryItem entity, ImageGalleryItemRequest request) => entity.Apply(request);
}
