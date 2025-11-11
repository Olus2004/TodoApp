using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class UserProfile
{
    public int ProfileId { get; set; }

    public int UserId { get; set; }

    public string? Bio { get; set; }

    public string? Skills { get; set; }

    public string? Timezone { get; set; }

    public string? Language { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Address { get; set; }

    public string? EmergencyContact { get; set; }

    public virtual User User { get; set; } = null!;
}
