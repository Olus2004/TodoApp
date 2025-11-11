using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Holiday
{
    public int HolidayId { get; set; }

    public string HolidayName { get; set; } = null!;

    public DateOnly HolidayDate { get; set; }

    public bool? IsRecurring { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }
}
