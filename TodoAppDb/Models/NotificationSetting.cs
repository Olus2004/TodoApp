using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class NotificationSetting
{
    public int SettingId { get; set; }

    public int UserId { get; set; }

    public bool? EmailNotification { get; set; }

    public bool? PushNotification { get; set; }

    public bool? TaskAssigned { get; set; }

    public bool? TaskDueDate { get; set; }

    public bool? TaskComment { get; set; }

    public bool? TaskStatusChange { get; set; }

    public bool? MentionNotification { get; set; }

    public bool? DailySummary { get; set; }

    public virtual User User { get; set; } = null!;
}
