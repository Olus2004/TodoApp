using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Milestone
{
    public int MilestoneId { get; set; }

    public int? ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? DueDate { get; set; }

    public short? Status { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Project? Project { get; set; }
}
