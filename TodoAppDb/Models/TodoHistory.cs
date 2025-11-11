using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoHistory
{
    public int HistoryId { get; set; }

    public int TaskId { get; set; }

    public int ChangedBy { get; set; }

    public string FieldName { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? ChangeType { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual User ChangedByNavigation { get; set; } = null!;

    public virtual TodoTask Task { get; set; } = null!;
}
