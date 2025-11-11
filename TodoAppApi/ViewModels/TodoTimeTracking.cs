using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoTimeTracking
{
    public int TrackingId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Description { get; set; }

    public bool? IsBillable { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TodoTask Task { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
