using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class ResourceBooking
{
    public int BookingId { get; set; }

    public int ResourceId { get; set; }

    public int UserId { get; set; }

    public int? ProjectId { get; set; }

    public DateOnly BookingDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int? Quantity { get; set; }

    public string? Purpose { get; set; }

    public short? Status { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Project? Project { get; set; }

    public virtual Resource Resource { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
