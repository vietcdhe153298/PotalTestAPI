using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/how-do-i")]
public class HowDoIController(
    IContentService<HowDoIItem> service,
    IEntityMapper<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse> mapper)
    : BaseEntityController<HowDoIItem, HowDoIItemRequest, HowDoIItemResponse>(service, mapper);
