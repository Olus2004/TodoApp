using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Report
{
    public int ReportId { get; set; }

    public string ReportName { get; set; } = null!;

    public short? ReportType { get; set; }

    public int CreatedBy { get; set; }

    public int? ProjectId { get; set; }

    public DateOnly? DateFrom { get; set; }

    public DateOnly? DateTo { get; set; }

    public string? Content { get; set; }

    public string? FilePath { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Project? Project { get; set; }
}
