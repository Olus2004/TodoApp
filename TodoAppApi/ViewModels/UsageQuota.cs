using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class UsageQuota
{
    public int QuotaId { get; set; }

    public int UserId { get; set; }

    public int PlanId { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public int? StorageUsedMb { get; set; }

    public int? TasksCreated { get; set; }

    public int? ProjectsCreated { get; set; }

    public int? ApiCallsCount { get; set; }

    public DateTime? LastUpdated { get; set; }

    public virtual SubscriptionPlan Plan { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
