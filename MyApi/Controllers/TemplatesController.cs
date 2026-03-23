using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/templates")]
public class TemplatesController(IContentService<TemplateItem> service)
    : BaseCrudController<TemplateItem, TemplateItemRequest, TemplateItemResponse>(service)
{
    protected override TemplateItem ToEntity(TemplateItemRequest request) => request.ToEntity();
    protected override TemplateItemResponse ToResponse(TemplateItem entity) => entity.ToResponse();
    protected override void Apply(TemplateItem entity, TemplateItemRequest request) => entity.Apply(request);
}
