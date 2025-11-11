using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Project
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = null!;

    public string? Description { get; set; }

    public string? ProjectCode { get; set; }

    public int ManagerId { get; set; }

    public short? Status { get; set; }

    public short? Priority { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? Budget { get; set; }

    public int? ProgressPercentage { get; set; }

    public string? ColorCode { get; set; }

    public bool? IsArchived { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User Manager { get; set; } = null!;

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    public virtual ICollection<PeerFeedback> PeerFeedbacks { get; set; } = new List<PeerFeedback>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual ICollection<ResourceBooking> ResourceBookings { get; set; } = new List<ResourceBooking>();

    public virtual ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
}
