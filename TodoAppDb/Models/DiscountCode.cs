using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class DiscountCode
{
    public int DiscountId { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public short? DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public decimal? MinPurchaseAmount { get; set; }

    public int? MaxUsageCount { get; set; }

    public int? CurrentUsageCount { get; set; }

    public DateOnly? ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<DiscountUsage> DiscountUsages { get; set; } = new List<DiscountUsage>();
}
