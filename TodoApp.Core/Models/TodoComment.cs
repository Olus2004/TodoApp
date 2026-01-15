namespace TodoApp.Core.Models;

public class TodoComment : BaseEntity
{
    public int CommentId { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = null!;
    public bool IsEdited { get; set; }

    public TodoTask Task { get; set; } = null!;
    public User User { get; set; } = null!;
    public TodoComment? ParentComment { get; set; }
    public ICollection<TodoComment> Replies { get; set; } = new HashSet<TodoComment>();
}

