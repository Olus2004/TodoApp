using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Faq
{
    public int FaqId { get; set; }

    public string Question { get; set; } = null!;

    public string Answer { get; set; } = null!;

    public string? Category { get; set; }

    public int? OrderIndex { get; set; }

    public int? ViewCount { get; set; }

    public bool? IsPublished { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;
}
