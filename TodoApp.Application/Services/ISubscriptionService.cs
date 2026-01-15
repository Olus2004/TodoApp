using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionPlanResponse>> GetPlansAsync(CancellationToken cancellationToken = default);
    Task<SubscriptionResponse> SubscribeAsync(int userId, SubscribeRequest request, CancellationToken cancellationToken = default);
}

