using System.ComponentModel.DataAnnotations;

namespace TodoAppFrontend.Models;

public class TodoTask
{
    public int TaskId { get; set; }
    
    [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
    [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? ProjectId { get; set; }
    public int CreatedBy { get; set; }
    public int? AssignedTo { get; set; }
    public short? Priority { get; set; }
    public short? Status { get; set; }
    public int? ProgressPercentage { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    public string? Tags { get; set; }
    public bool? IsRecurring { get; set; }
    public int? ParentTaskId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

