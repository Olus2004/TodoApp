using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Documentation
{
    public int DocId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string? Category { get; set; }

    public string? Tags { get; set; }

    public string? FilePath { get; set; }

    public string? Version { get; set; }

    public bool? IsPublished { get; set; }

    public int? ViewCount { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;
}
