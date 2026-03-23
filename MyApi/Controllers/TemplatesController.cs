using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/templates")]
public class TemplatesController(
    IContentService<TemplateItem> service,
    IEntityMapper<TemplateItem, TemplateItemRequest, TemplateItemResponse> mapper)
    : BaseEntityController<TemplateItem, TemplateItemRequest, TemplateItemResponse>(service, mapper);
