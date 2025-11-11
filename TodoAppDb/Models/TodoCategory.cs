using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public string? ColorCode { get; set; }

    public string? Icon { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
}
