using MyApi.Application.Interfaces;
using MyApi.Domain.Common;

namespace MyApi.Application.Services;

public class ContentService<TEntity>(IRepository<TEntity> repository) : IContentService<TEntity>
    where TEntity : class, IEntity
{
    public Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        repository.AddAsync(entity, cancellationToken);

    public async Task<TEntity?> UpdateAsync(int id, Action<TEntity> updateAction, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        updateAction(entity);
        await repository.UpdateAsync(entity, cancellationToken);
        return entity;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);
}
