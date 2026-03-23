using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/documents")]
public class DocumentsController(
    IContentService<DocumentItem> service,
    IEntityMapper<DocumentItem, DocumentItemRequest, DocumentItemResponse> mapper)
    : BaseEntityController<DocumentItem, DocumentItemRequest, DocumentItemResponse>(service, mapper);
