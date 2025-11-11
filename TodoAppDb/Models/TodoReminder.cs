using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoReminder
{
    public int ReminderId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public DateTime ReminderTime { get; set; }

    public short? ReminderType { get; set; }

    public string? Message { get; set; }

    public bool? IsSent { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TodoTask Task { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
