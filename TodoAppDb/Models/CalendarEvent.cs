using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class CalendarEvent
{
    public int EventId { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public short? EventType { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Location { get; set; }

    public bool? IsAllDay { get; set; }

    public short? RecurrencePattern { get; set; }

    public string? ColorCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
