using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Application.Mappings;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/news")]
public class NewsController(IContentService<NewsArticle> service)
    : BaseCrudController<NewsArticle, NewsArticleRequest, NewsArticleResponse>(service)
{
    protected override NewsArticle ToEntity(NewsArticleRequest request) => request.ToEntity();
    protected override NewsArticleResponse ToResponse(NewsArticle entity) => entity.ToResponse();
    protected override void Apply(NewsArticle entity, NewsArticleRequest request) => entity.Apply(request);
}
