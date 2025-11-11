using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class PersonalGoal
{
    public int GoalId { get; set; }

    public int UserId { get; set; }

    public string GoalTitle { get; set; } = null!;

    public string? Description { get; set; }

    public short? GoalType { get; set; }

    public decimal? TargetValue { get; set; }

    public decimal? CurrentValue { get; set; }

    public string? Unit { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public short? Status { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
