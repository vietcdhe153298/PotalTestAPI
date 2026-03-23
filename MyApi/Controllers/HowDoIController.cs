using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/how-do-i")]
public class HowDoIController(IContentService<HowDoIItem> service)
    : BaseCrudController<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse>(service)
{
    protected override HowDoIItem ToEntity(HowDoIItemRequest request) => request.ToEntity();
    protected override HowDoIItemResponse ToResponse(HowDoIItem entity) => entity.ToResponse();
    protected override void Apply(HowDoIItem entity, HowDoIItemRequest request) => entity.Apply(request);
}
