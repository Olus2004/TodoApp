namespace TodoApp.Core.Models;

public class UserProfile
{
    public int ProfileId { get; set; }
    public int UserId { get; set; }
    public string? Bio { get; set; }
    public string? Skills { get; set; }
    public string Timezone { get; set; } = "Asia/Ho_Chi_Minh";
    public string Language { get; set; } = "vi";
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? EmergencyContact { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}

public class LoginHistory
{
    public int HistoryId { get; set; }
    public int UserId { get; set; }
    public DateTime? LoginTime { get; set; }
    public string? IpAddress { get; set; }
    public string? DeviceInfo { get; set; }
    public string? Browser { get; set; }
    public short LoginStatus { get; set; } = 1;

    public User User { get; set; } = null!;
}

public class ActivityStatistic
{
    public int StatId { get; set; }
    public int UserId { get; set; }
    public DateOnly Date { get; set; }
    public int TasksCompleted { get; set; }
    public int TasksCreated { get; set; }
    public decimal HoursWorked { get; set; }
    public int CommentsPosted { get; set; }
    public int FilesUploaded { get; set; }
    public int? ProductivityScore { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}

public class AuthenticationToken
{
    public int TokenId { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; } = null!;
    public short TokenType { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}

public class SystemConfig
{
    public int ConfigId { get; set; }
    public string ConfigKey { get; set; } = null!;
    public string? ConfigValue { get; set; }
    public string? Description { get; set; }
    public string? DataType { get; set; }
    public bool IsPublic { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public User? UpdatedByUser { get; set; }
}

public class AuditLog
{
    public int LogId { get; set; }
    public int? UserId { get; set; }
    public string ActionType { get; set; } = null!;
    public string? TableName { get; set; }
    public int? RecordId { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();
}

public class Permission
{
    public int PermissionId { get; set; }
    public string PermissionName { get; set; } = null!;
    public string? Resource { get; set; }
    public string? Action { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RolePermission
{
    public int RolePermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;

    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public class UserRole
{
    public int UserRoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? AssignedBy { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

public class NotificationSetting
{
    public int SettingId { get; set; }
    public int UserId { get; set; }
    public bool EmailNotification { get; set; } = true;
    public bool PushNotification { get; set; } = true;
    public bool TaskAssigned { get; set; } = true;
    public bool TaskDueDate { get; set; } = true;
    public bool TaskComment { get; set; } = true;
    public bool TaskStatusChange { get; set; } = true;
    public bool MentionNotification { get; set; } = true;
    public bool DailySummary { get; set; }

    public User User { get; set; } = null!;
}

public class Notification
{
    public int NotificationId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
    public short? NotificationType { get; set; }
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public short Priority { get; set; } = 2;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}

public class DirectMessage
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string Content { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TodoChecklist
{
    public int ChecklistId { get; set; }
    public int TaskId { get; set; }
    public string ItemTitle { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int? CompletedBy { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int OrderIndex { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TodoAttachment
{
    public int AttachmentId { get; set; }
    public int TaskId { get; set; }
    public string FileName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public int? FileSize { get; set; }
    public string? FileType { get; set; }
    public int UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class TodoHistory
{
    public int HistoryId { get; set; }
    public int TaskId { get; set; }
    public int ChangedBy { get; set; }
    public string FieldName { get; set; } = null!;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? ChangeType { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class TodoRecurringTask
{
    public int RecurringId { get; set; }
    public int TaskId { get; set; }
    public short? RecurrencePattern { get; set; }
    public int RecurrenceInterval { get; set; } = 1;
    public string? RecurrenceDays { get; set; }
    public DateTime? RecurrenceEndDate { get; set; }
    public DateTime? LastGeneratedDate { get; set; }
}

public class Project
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = null!;
    public string? Description { get; set; }
    public string? ProjectCode { get; set; }
    public int ManagerId { get; set; }
    public short Status { get; set; } = 1;
    public short Priority { get; set; } = 2;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public int ProgressPercentage { get; set; }
    public string? ColorCode { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class ProjectMember
{
    public int MemberId { get; set; }
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public string? RoleInProject { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Project Project { get; set; } = null!;
}

public class Team
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = null!;
    public string? Description { get; set; }
    public int? ProjectId { get; set; }
    public int? TeamLeaderId { get; set; }
    public string? Department { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project? Project { get; set; }
}

public class TeamMember
{
    public int TeamMemberId { get; set; }
    public int TeamId { get; set; }
    public int UserId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class Milestone
{
    public int MilestoneId { get; set; }
    public int? ProjectId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public short Status { get; set; } = 1;
    public DateTime? CompletedAt { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Report
{
    public int ReportId { get; set; }
    public string ReportName { get; set; } = null!;
    public short? ReportType { get; set; }
    public int CreatedBy { get; set; }
    public int? ProjectId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? Content { get; set; }
    public string? FilePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CalendarEvent
{
    public int EventId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public short? EventType { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Location { get; set; }
    public bool IsAllDay { get; set; }
    public short? RecurrencePattern { get; set; }
    public string? ColorCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TodoReminder
{
    public int ReminderId { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime ReminderTime { get; set; }
    public short? ReminderType { get; set; }
    public string? Message { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WorkSchedule
{
    public int ScheduleId { get; set; }
    public int UserId { get; set; }
    public string? ScheduleName { get; set; }
    public short? DayOfWeek { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public bool IsWorkingDay { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Holiday
{
    public int HolidayId { get; set; }
    public string HolidayName { get; set; } = null!;
    public DateOnly HolidayDate { get; set; }
    public bool IsRecurring { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TodoTimeTracking
{
    public int TrackingId { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string? Description { get; set; }
    public bool IsBillable { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class PerformanceReview
{
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public int ReviewerId { get; set; }
    public DateOnly? ReviewPeriodStart { get; set; }
    public DateOnly? ReviewPeriodEnd { get; set; }
    public decimal? OverallRating { get; set; }
    public int? ProductivityScore { get; set; }
    public int? QualityScore { get; set; }
    public int? CollaborationScore { get; set; }
    public int? PunctualityScore { get; set; }
    public string? Strengths { get; set; }
    public string? AreasForImprovement { get; set; }
    public string? Goals { get; set; }
    public string? Comments { get; set; }
    public short Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class PeerFeedback
{
    public int FeedbackId { get; set; }
    public int FromUserId { get; set; }
    public int ToUserId { get; set; }
    public int? ProjectId { get; set; }
    public int? Rating { get; set; }
    public string? FeedbackText { get; set; }
    public bool IsAnonymous { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Resource
{
    public int ResourceId { get; set; }
    public string ResourceName { get; set; } = null!;
    public short? ResourceType { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public int Quantity { get; set; } = 1;
    public int AvailableQuantity { get; set; } = 1;
    public short Status { get; set; } = 1;
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class ResourceBooking
{
    public int BookingId { get; set; }
    public int ResourceId { get; set; }
    public int UserId { get; set; }
    public int? ProjectId { get; set; }
    public DateOnly BookingDate { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public int Quantity { get; set; } = 1;
    public string? Purpose { get; set; }
    public short Status { get; set; } = 1;
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Documentation
{
    public int DocId { get; set; }
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
    public string? Category { get; set; }
    public string? Tags { get; set; }
    public string? FilePath { get; set; }
    public string? Version { get; set; } = "1.0";
    public bool IsPublished { get; set; }
    public int ViewCount { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class Faq
{
    public int FaqId { get; set; }
    public string Question { get; set; } = null!;
    public string Answer { get; set; } = null!;
    public string? Category { get; set; }
    public int OrderIndex { get; set; }
    public int ViewCount { get; set; }
    public bool IsPublished { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class SupportTicket
{
    public int TicketId { get; set; }
    public string TicketNumber { get; set; } = null!;
    public int UserId { get; set; }
    public string Subject { get; set; } = null!;
    public string Description { get; set; } = null!;
    public short Priority { get; set; } = 2;
    public short Status { get; set; } = 1;
    public short? Category { get; set; }
    public int? AssignedTo { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class TicketResponse
{
    public int ResponseId { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string ResponseText { get; set; } = null!;
    public bool IsInternalNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class SubscriptionPlan
{
    public int PlanId { get; set; }
    public string PlanName { get; set; } = null!;
    public short? PlanType { get; set; }
    public string? Description { get; set; }
    public decimal? PriceMonthly { get; set; }
    public decimal? PriceYearly { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxProjects { get; set; }
    public int? MaxStorageGb { get; set; }
    public int? MaxTasksPerProject { get; set; }
    public string? Features { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class UserSubscription
{
    public int SubscriptionId { get; set; }
    public int UserId { get; set; }
    public int PlanId { get; set; }
    public short? BillingCycle { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public short Status { get; set; } = 1;
    public bool AutoRenew { get; set; } = true;
    public decimal? AmountPaid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }
}

public class PaymentHistory
{
    public int PaymentId { get; set; }
    public int SubscriptionId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";
    public short? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
    public short PaymentStatus { get; set; } = 1;
    public DateTime? PaymentDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Invoice
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = null!;
    public int UserId { get; set; }
    public int? SubscriptionId { get; set; }
    public int? PaymentId { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public short Status { get; set; } = 1;
    public DateOnly? PaidDate { get; set; }
    public string? FilePath { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DiscountCode
{
    public int DiscountId { get; set; }
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public short? DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinPurchaseAmount { get; set; }
    public decimal? MaxUsageCount { get; set; }
    public int CurrentUsageCount { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DiscountUsage
{
    public int UsageId { get; set; }
    public int DiscountId { get; set; }
    public int UserId { get; set; }
    public int? PaymentId { get; set; }
    public DateTime UsedAt { get; set; } = DateTime.UtcNow;
}

public class UsageQuota
{
    public int QuotaId { get; set; }
    public int UserId { get; set; }
    public int PlanId { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public int StorageUsedMb { get; set; }
    public int TasksCreated { get; set; }
    public int ProjectsCreated { get; set; }
    public int ApiCallsCount { get; set; }
    public DateTime? LastUpdated { get; set; }
}

public class PremiumFeature
{
    public int FeatureId { get; set; }
    public string FeatureName { get; set; } = null!;
    public string FeatureKey { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public short? RequiredPlanLevel { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

