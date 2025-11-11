using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class ActivityStatistic
{
    public int StatId { get; set; }

    public int UserId { get; set; }

    public DateOnly Date { get; set; }

    public int? TasksCompleted { get; set; }

    public int? TasksCreated { get; set; }

    public decimal? HoursWorked { get; set; }

    public int? CommentsPosted { get; set; }

    public int? FilesUploaded { get; set; }

    public int? ProductivityScore { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
