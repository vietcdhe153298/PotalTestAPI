using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;

namespace MyApi.Controllers;

[Route("api/news")]
public class NewsController(
    IContentService<NewsArticle> service,
    IEntityMapper<NewsArticle, NewsArticleRequest, NewsArticleResponse> mapper)
    : BaseEntityController<NewsArticle, NewsArticleRequest, NewsArticleResponse>(service, mapper);
