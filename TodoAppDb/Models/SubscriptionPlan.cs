using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class SubscriptionPlan
{
    public int PlanId { get; set; }

    public string PlanName { get; set; } = null!;

    public short? PlanType { get; set; }

    public string? Description { get; set; }

    public decimal? PriceMonthly { get; set; }

    public decimal? PriceYearly { get; set; }

    public int? MaxUsers { get; set; }

    public int? MaxProjects { get; set; }

    public int? MaxStorageGb { get; set; }

    public int? MaxTasksPerProject { get; set; }

    public string? Features { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<UsageQuota> UsageQuota { get; set; } = new List<UsageQuota>();

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
}
