using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class PerformanceReview
{
    public int ReviewId { get; set; }

    public int UserId { get; set; }

    public int ReviewerId { get; set; }

    public DateOnly? ReviewPeriodStart { get; set; }

    public DateOnly? ReviewPeriodEnd { get; set; }

    public decimal? OverallRating { get; set; }

    public int? ProductivityScore { get; set; }

    public int? QualityScore { get; set; }

    public int? CollaborationScore { get; set; }

    public int? PunctualityScore { get; set; }

    public string? Strengths { get; set; }

    public string? AreasForImprovement { get; set; }

    public string? Goals { get; set; }

    public string? Comments { get; set; }

    public short? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User Reviewer { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
