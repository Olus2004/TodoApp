using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ApplicationDbContext _db;

    public SubscriptionService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<SubscriptionPlanResponse>> GetPlansAsync(CancellationToken cancellationToken = default)
    {
        var plans = await _db.SubscriptionPlans.AsNoTracking().Where(p => p.IsActive).ToListAsync(cancellationToken);
        return plans.Select(p => new SubscriptionPlanResponse(p.PlanId, p.PlanName, p.PriceMonthly, p.PriceYearly, p.IsActive));
    }

    public async Task<SubscriptionResponse> SubscribeAsync(int userId, SubscribeRequest request, CancellationToken cancellationToken = default)
    {
        if (!await _db.SubscriptionPlans.AnyAsync(p => p.PlanId == request.PlanId && p.IsActive, cancellationToken))
        {
            throw new InvalidOperationException("Plan not available.");
        }

        var subscription = new UserSubscription
        {
            UserId = userId,
            PlanId = request.PlanId,
            BillingCycle = request.BillingCycle,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = 1,
            AutoRenew = request.AutoRenew,
            CreatedAt = DateTime.UtcNow
        };
        _db.UserSubscriptions.Add(subscription);
        await _db.SaveChangesAsync(cancellationToken);

        return new SubscriptionResponse(subscription.SubscriptionId, subscription.PlanId, subscription.Status, subscription.StartDate, subscription.EndDate, subscription.AutoRenew);
    }
}

