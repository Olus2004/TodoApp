namespace TodoApp.Core.Models;

public class User : BaseEntity
{
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public short Status { get; set; } = 1;
    public DateTime? LastLogin { get; set; }

    public ICollection<TodoTask> CreatedTasks { get; set; } = new HashSet<TodoTask>();
    public ICollection<TodoTask> AssignedTasks { get; set; } = new HashSet<TodoTask>();
}

