namespace TodoApp.Core.Models;

public class TodoCategory : BaseEntity
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public string? ColorCode { get; set; }
    public string? Icon { get; set; }

    public ICollection<TodoTask> Tasks { get; set; } = new HashSet<TodoTask>();
}

