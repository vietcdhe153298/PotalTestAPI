using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/events")]
public class EventsController(
    IContentService<EventItem> service,
    IEntityMapper<EventItem, EventItemRequest, EventItemResponse> mapper)
    : BaseEntityController<EventItem, EventItemRequest, EventItemResponse>(service, mapper);
