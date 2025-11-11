using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class UserSubscription
{
    public int SubscriptionId { get; set; }

    public int UserId { get; set; }

    public int PlanId { get; set; }

    public short? BillingCycle { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public short? Status { get; set; }

    public bool? AutoRenew { get; set; }

    public decimal? AmountPaid { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<PaymentHistory> PaymentHistories { get; set; } = new List<PaymentHistory>();

    public virtual SubscriptionPlan Plan { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
