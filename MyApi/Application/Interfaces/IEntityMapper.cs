namespace MyApi.Application.Interfaces;

public interface IEntityMapper<TEntity, TRequest, TResponse>
{
    TEntity ToEntity(TRequest request);
    TResponse ToResponse(TEntity entity);
    void Apply(TEntity entity, TRequest request);
}
