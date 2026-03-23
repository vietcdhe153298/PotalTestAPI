using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Interfaces;
using MyApi.Domain.Common;

namespace MyApi.Controllers;

[ApiController]
public abstract class BaseCrudController<TEntity, TRequest, TResponse>(IContentService<TEntity> service) : ControllerBase
    where TEntity : class, IEntity
{
    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await service.GetAllAsync(cancellationToken);
        return Ok(entities.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : Ok(ToResponse(entity));
    }

    [HttpPost]
    public virtual async Task<ActionResult<TResponse>> Create([FromBody] TRequest request, CancellationToken cancellationToken)
    {
        var entity = await service.CreateAsync(ToEntity(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> Update(int id, [FromBody] TRequest request, CancellationToken cancellationToken)
    {
        var entity = await service.UpdateAsync(id, current => Apply(current, request), cancellationToken);
        return entity is null ? NotFound() : Ok(ToResponse(entity));
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    protected abstract TEntity ToEntity(TRequest request);
    protected abstract TResponse ToResponse(TEntity entity);
    protected abstract void Apply(TEntity entity, TRequest request);
}
