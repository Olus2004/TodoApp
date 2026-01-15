namespace TodoApp.Core.Models;

public class TodoTask : BaseEntity
{
    public int TaskId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? ProjectId { get; set; }
    public int CreatedBy { get; set; }
    public int? AssignedTo { get; set; }
    public short Priority { get; set; } = 2;
    public short Status { get; set; } = 1;
    public int ProgressPercentage { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    public string? Tags { get; set; }
    public bool IsRecurring { get; set; }
    public int? ParentTaskId { get; set; }

    public TodoCategory? Category { get; set; }
    public Project? Project { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public User? AssignedToUser { get; set; }
    public TodoTask? ParentTask { get; set; }
    public ICollection<TodoTask> SubTasks { get; set; } = new HashSet<TodoTask>();
    public ICollection<TodoComment> Comments { get; set; } = new HashSet<TodoComment>();
}

