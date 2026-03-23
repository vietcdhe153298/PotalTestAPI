using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/quick-links")]
public class QuickLinksController(IContentService<QuickLink> service)
    : BaseCrudController<QuickLink, QuickLinkRequest, QuickLinkResponse>(service)
{
    protected override QuickLink ToEntity(QuickLinkRequest request) => request.ToEntity();
    protected override QuickLinkResponse ToResponse(QuickLink entity) => entity.ToResponse();
    protected override void Apply(QuickLink entity, QuickLinkRequest request) => entity.Apply(request);
}
