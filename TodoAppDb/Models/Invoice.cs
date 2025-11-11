using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int UserId { get; set; }

    public int? SubscriptionId { get; set; }

    public int? PaymentId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public short? Status { get; set; }

    public DateOnly? PaidDate { get; set; }

    public string? FilePath { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual PaymentHistory? Payment { get; set; }

    public virtual UserSubscription? Subscription { get; set; }

    public virtual User User { get; set; } = null!;
}
