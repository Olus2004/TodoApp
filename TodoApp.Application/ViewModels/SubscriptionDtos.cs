namespace TodoApp.Application.ViewModels;

public record SubscriptionPlanResponse(int PlanId, string PlanName, decimal? PriceMonthly, decimal? PriceYearly, bool IsActive);
public record SubscribeRequest(int PlanId, short BillingCycle, DateOnly StartDate, DateOnly EndDate, bool AutoRenew);
public record SubscriptionResponse(int SubscriptionId, int PlanId, short Status, DateOnly StartDate, DateOnly EndDate, bool AutoRenew);

