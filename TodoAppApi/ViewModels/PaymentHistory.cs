using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class PaymentHistory
{
    public int PaymentId { get; set; }

    public int SubscriptionId { get; set; }

    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public short? PaymentMethod { get; set; }

    public string? TransactionId { get; set; }

    public short? PaymentStatus { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? InvoiceNumber { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<DiscountUsage> DiscountUsages { get; set; } = new List<DiscountUsage>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual UserSubscription Subscription { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
