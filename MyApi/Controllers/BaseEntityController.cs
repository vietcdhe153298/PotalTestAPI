using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Interfaces;
using MyApi.Domain.Common;

namespace MyApi.Controllers;

[ApiController]
public abstract class BaseEntityController<TEntity, TRequest, TResponse>(
    IContentService<TEntity> service,
    IEntityMapper<TEntity, TRequest, TResponse> mapper) : ControllerBase
    where TEntity : class, IEntity
{
    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await service.GetAllAsync(cancellationToken);
        return Ok(entities.Select(mapper.ToResponse));
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return Ok(mapper.ToResponse(entity));
    }

    [HttpPost]
    public virtual async Task<ActionResult<TResponse>> Create([FromBody] TRequest request, CancellationToken cancellationToken)
    {
        var entity = await service.CreateAsync(mapper.ToEntity(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, mapper.ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> Update(int id, [FromBody] TRequest request, CancellationToken cancellationToken)
    {
        var entity = await service.UpdateAsync(id, current => mapper.Apply(current, request), cancellationToken);
        return Ok(mapper.ToResponse(entity));
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
