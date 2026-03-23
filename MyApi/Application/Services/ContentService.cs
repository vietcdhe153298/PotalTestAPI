using MyApi.Application.Interfaces;
using MyApi.Domain.Common;
using MyApi.Domain.Exceptions;

namespace MyApi.Application.Services;

public class ContentService<TEntity>(IRepository<TEntity> repository) : IContentService<TEntity>
    where TEntity : class, IEntity
{
    public Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");
    }

    public Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ValidateEntity(entity);
        return repository.AddAsync(entity, cancellationToken);
    }

    public async Task<TEntity> UpdateAsync(int id, Action<TEntity> updateAction, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        ArgumentNullException.ThrowIfNull(updateAction);

        var entity = await GetByIdAsync(id, cancellationToken);
        updateAction(entity);
        await repository.UpdateAsync(entity, cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");
        }
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ValidationException("Id must be greater than 0.");
        }
    }

    private static void ValidateEntity(TEntity entity)
    {
        if (entity is null)
        {
            throw new ValidationException("Request body is required.");
        }
    }
}
