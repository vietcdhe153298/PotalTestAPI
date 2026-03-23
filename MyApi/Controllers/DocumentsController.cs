using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/documents")]
public class DocumentsController(IContentService<DocumentItem> service)
    : BaseCrudController<DocumentItem, DocumentItemRequest, DocumentItemResponse>(service)
{
    protected override DocumentItem ToEntity(DocumentItemRequest request) => request.ToEntity();
    protected override DocumentItemResponse ToResponse(DocumentItem entity) => entity.ToResponse();
    protected override void Apply(DocumentItem entity, DocumentItemRequest request) => entity.Apply(request);
}
