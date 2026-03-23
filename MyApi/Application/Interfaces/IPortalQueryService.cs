using MyApi.Application.Contracts;

namespace MyApi.Application.Interfaces;

public interface IPortalQueryService
{
    Task<PortalHomeResponse> GetHomeAsync(CancellationToken cancellationToken = default);
}
