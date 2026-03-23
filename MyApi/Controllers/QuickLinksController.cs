using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/quick-links")]
public class QuickLinksController(
    IContentService<QuickLink> service,
    IEntityMapper<QuickLink, QuickLinkRequest, QuickLinkResponse> mapper)
    : BaseEntityController<QuickLink, QuickLinkRequest, QuickLinkResponse>(service, mapper);
