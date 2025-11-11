using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoRecurringTask
{
    public int RecurringId { get; set; }

    public int TaskId { get; set; }

    public short? RecurrencePattern { get; set; }

    public int? RecurrenceInterval { get; set; }

    public string? RecurrenceDays { get; set; }

    public DateOnly? RecurrenceEndDate { get; set; }

    public DateOnly? LastGeneratedDate { get; set; }

    public virtual TodoTask Task { get; set; } = null!;
}
