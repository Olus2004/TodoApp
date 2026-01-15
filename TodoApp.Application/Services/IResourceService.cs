using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface IResourceService
{
    Task<IEnumerable<ResourceResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ResourceResponse> CreateAsync(int userId, ResourceRequest request, CancellationToken cancellationToken = default);
    Task<ResourceResponse?> UpdateAsync(int id, ResourceRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

