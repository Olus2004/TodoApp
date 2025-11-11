using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class User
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

    public short? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual ICollection<ActivityStatistic> ActivityStatistics { get; set; } = new List<ActivityStatistic>();

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<AuthenticationToken> AuthenticationTokens { get; set; } = new List<AuthenticationToken>();

    public virtual ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();

    public virtual ICollection<DirectMessage> DirectMessageReceivers { get; set; } = new List<DirectMessage>();

    public virtual ICollection<DirectMessage> DirectMessageSenders { get; set; } = new List<DirectMessage>();

    public virtual ICollection<DiscountUsage> DiscountUsages { get; set; } = new List<DiscountUsage>();

    public virtual ICollection<Documentation> Documentations { get; set; } = new List<Documentation>();

    public virtual ICollection<Faq> Faqs { get; set; } = new List<Faq>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    public virtual NotificationSetting? NotificationSetting { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<PaymentHistory> PaymentHistories { get; set; } = new List<PaymentHistory>();

    public virtual ICollection<PeerFeedback> PeerFeedbackFromUsers { get; set; } = new List<PeerFeedback>();

    public virtual ICollection<PeerFeedback> PeerFeedbackToUsers { get; set; } = new List<PeerFeedback>();

    public virtual ICollection<PerformanceReview> PerformanceReviewReviewers { get; set; } = new List<PerformanceReview>();

    public virtual ICollection<PerformanceReview> PerformanceReviewUsers { get; set; } = new List<PerformanceReview>();

    public virtual ICollection<PersonalGoal> PersonalGoals { get; set; } = new List<PersonalGoal>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual ICollection<ResourceBooking> ResourceBookingApprovedByNavigations { get; set; } = new List<ResourceBooking>();

    public virtual ICollection<ResourceBooking> ResourceBookingUsers { get; set; } = new List<ResourceBooking>();

    public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();

    public virtual ICollection<SupportTicket> SupportTicketAssignedToNavigations { get; set; } = new List<SupportTicket>();

    public virtual ICollection<SupportTicket> SupportTicketUsers { get; set; } = new List<SupportTicket>();

    public virtual ICollection<SystemConfig> SystemConfigs { get; set; } = new List<SystemConfig>();

    public virtual ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();

    public virtual ICollection<TicketResponse> TicketResponses { get; set; } = new List<TicketResponse>();

    public virtual ICollection<TodoAttachment> TodoAttachments { get; set; } = new List<TodoAttachment>();

    public virtual ICollection<TodoChecklist> TodoChecklists { get; set; } = new List<TodoChecklist>();

    public virtual ICollection<TodoComment> TodoComments { get; set; } = new List<TodoComment>();

    public virtual ICollection<TodoHistory> TodoHistories { get; set; } = new List<TodoHistory>();

    public virtual ICollection<TodoReminder> TodoReminders { get; set; } = new List<TodoReminder>();

    public virtual ICollection<TodoTask> TodoTaskAssignedToNavigations { get; set; } = new List<TodoTask>();

    public virtual ICollection<TodoTask> TodoTaskCreatedByNavigations { get; set; } = new List<TodoTask>();

    public virtual ICollection<TodoTimeTracking> TodoTimeTrackings { get; set; } = new List<TodoTimeTracking>();

    public virtual ICollection<UsageQuota> UsageQuota { get; set; } = new List<UsageQuota>();

    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();

    public virtual ICollection<UserRole> UserRoleAssignedByNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUsers { get; set; } = new List<UserRole>();

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();

    public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
}
