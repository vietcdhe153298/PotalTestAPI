using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/announcements")]
public class AnnouncementsController(
    IContentService<Announcement> service,
    IEntityMapper<Announcement, AnnouncementRequest, AnnouncementResponse> mapper)
    : BaseEntityController<Announcement, AnnouncementRequest, AnnouncementResponse>(service, mapper);
