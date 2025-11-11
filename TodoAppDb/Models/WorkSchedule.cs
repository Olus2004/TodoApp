using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class WorkSchedule
{
    public int ScheduleId { get; set; }

    public int UserId { get; set; }

    public string? ScheduleName { get; set; }

    public short? DayOfWeek { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public bool? IsWorkingDay { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
