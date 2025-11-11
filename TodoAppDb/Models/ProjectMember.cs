using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class ProjectMember
{
    public int MemberId { get; set; }

    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public string? RoleInProject { get; set; }

    public DateTime? JoinedAt { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
