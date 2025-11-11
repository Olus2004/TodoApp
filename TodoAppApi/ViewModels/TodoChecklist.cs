using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoChecklist
{
    public int ChecklistId { get; set; }

    public int TaskId { get; set; }

    public string ItemTitle { get; set; } = null!;

    public bool? IsCompleted { get; set; }

    public int? CompletedBy { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int? OrderIndex { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? CompletedByNavigation { get; set; }

    public virtual TodoTask Task { get; set; } = null!;
}
