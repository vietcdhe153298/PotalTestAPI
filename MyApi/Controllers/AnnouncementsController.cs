using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/announcements")]
public class AnnouncementsController(IContentService<Announcement> service)
    : BaseCrudController<Announcement, AnnouncementRequest, AnnouncementResponse>(service)
{
    protected override Announcement ToEntity(AnnouncementRequest request) => request.ToEntity();
    protected override AnnouncementResponse ToResponse(Announcement entity) => entity.ToResponse();
    protected override void Apply(Announcement entity, AnnouncementRequest request) => entity.Apply(request);
}
