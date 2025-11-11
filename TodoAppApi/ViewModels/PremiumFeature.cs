using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class PremiumFeature
{
    public int FeatureId { get; set; }

    public string FeatureName { get; set; } = null!;

    public string FeatureKey { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public short? RequiredPlanLevel { get; set; }

    public DateTime? CreatedAt { get; set; }
}
