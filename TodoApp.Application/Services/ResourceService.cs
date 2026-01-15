using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class ResourceService : IResourceService
{
    private readonly ApplicationDbContext _db;

    public ResourceService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<ResourceResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Resources.AsNoTracking().ToListAsync(cancellationToken);
        return items.Select(r => new ResourceResponse(r.ResourceId, r.ResourceName, r.ResourceType, r.Quantity, r.AvailableQuantity, r.Status));
    }

    public async Task<ResourceResponse> CreateAsync(int userId, ResourceRequest request, CancellationToken cancellationToken = default)
    {
        var resource = new Resource
        {
            ResourceName = request.ResourceName,
            ResourceType = request.ResourceType,
            Description = request.Description,
            Location = request.Location,
            Quantity = request.Quantity,
            AvailableQuantity = request.Quantity,
            Status = request.Status,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };
        _db.Resources.Add(resource);
        await _db.SaveChangesAsync(cancellationToken);
        return new ResourceResponse(resource.ResourceId, resource.ResourceName, resource.ResourceType, resource.Quantity, resource.AvailableQuantity, resource.Status);
    }

    public async Task<ResourceResponse?> UpdateAsync(int id, ResourceRequest request, CancellationToken cancellationToken = default)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.ResourceId == id, cancellationToken);
        if (resource is null) return null;

        resource.ResourceName = request.ResourceName;
        resource.ResourceType = request.ResourceType;
        resource.Description = request.Description;
        resource.Location = request.Location;
        resource.Quantity = request.Quantity;
        resource.AvailableQuantity = Math.Min(resource.AvailableQuantity, request.Quantity);
        resource.Status = request.Status;
        resource.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResourceResponse(resource.ResourceId, resource.ResourceName, resource.ResourceType, resource.Quantity, resource.AvailableQuantity, resource.Status);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.ResourceId == id, cancellationToken);
        if (resource is null) return false;
        _db.Resources.Remove(resource);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

