using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class LoginHistory
{
    public int HistoryId { get; set; }

    public int UserId { get; set; }

    public DateTime? LoginTime { get; set; }

    public string? IpAddress { get; set; }

    public string? DeviceInfo { get; set; }

    public string? Browser { get; set; }

    public short? LoginStatus { get; set; }

    public virtual User User { get; set; } = null!;
}
