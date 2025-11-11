using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoComment
{
    public int CommentId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public int? ParentCommentId { get; set; }

    public string Content { get; set; } = null!;

    public bool? IsEdited { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<TodoComment> InverseParentComment { get; set; } = new List<TodoComment>();

    public virtual TodoComment? ParentComment { get; set; }

    public virtual TodoTask Task { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
