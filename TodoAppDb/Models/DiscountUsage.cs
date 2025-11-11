using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class DiscountUsage
{
    public int UsageId { get; set; }

    public int DiscountId { get; set; }

    public int UserId { get; set; }

    public int? PaymentId { get; set; }

    public DateTime? UsedAt { get; set; }

    public virtual DiscountCode Discount { get; set; } = null!;

    public virtual PaymentHistory? Payment { get; set; }

    public virtual User User { get; set; } = null!;
}
