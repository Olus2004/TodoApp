using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoTask
{
    public int TaskId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int? CategoryId { get; set; }

    public int? ProjectId { get; set; }

    public int CreatedBy { get; set; }

    public int? AssignedTo { get; set; }

    public short? Priority { get; set; }

    public short? Status { get; set; }

    public int? ProgressPercentage { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime? CompletedAt { get; set; }

    public decimal? EstimatedHours { get; set; }

    public decimal? ActualHours { get; set; }

    public string? Tags { get; set; }

    public bool? IsRecurring { get; set; }

    public int? ParentTaskId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? AssignedToNavigation { get; set; }

    public virtual TodoCategory? Category { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<TodoTask> InverseParentTask { get; set; } = new List<TodoTask>();

    public virtual TodoTask? ParentTask { get; set; }

    public virtual Project? Project { get; set; }

    public virtual ICollection<TodoAttachment> TodoAttachments { get; set; } = new List<TodoAttachment>();

    public virtual ICollection<TodoChecklist> TodoChecklists { get; set; } = new List<TodoChecklist>();

    public virtual ICollection<TodoComment> TodoComments { get; set; } = new List<TodoComment>();

    public virtual ICollection<TodoHistory> TodoHistories { get; set; } = new List<TodoHistory>();

    public virtual ICollection<TodoRecurringTask> TodoRecurringTasks { get; set; } = new List<TodoRecurringTask>();

    public virtual ICollection<TodoReminder> TodoReminders { get; set; } = new List<TodoReminder>();

    public virtual ICollection<TodoTimeTracking> TodoTimeTrackings { get; set; } = new List<TodoTimeTracking>();
}
