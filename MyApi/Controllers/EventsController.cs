using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/events")]
public class EventsController(IContentService<EventItem> service)
    : BaseCrudController<EventItem, EventItemRequest, EventItemResponse>(service)
{
    protected override EventItem ToEntity(EventItemRequest request) => request.ToEntity();
    protected override EventItemResponse ToResponse(EventItem entity) => entity.ToResponse();
    protected override void Apply(EventItem entity, EventItemRequest request) => entity.Apply(request);
}
