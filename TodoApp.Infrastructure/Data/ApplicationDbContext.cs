using Microsoft.EntityFrameworkCore;
using TodoApp.Core.Models;

namespace TodoApp.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TodoCategory> TodoCategories => Set<TodoCategory>();
    public DbSet<TodoTask> TodoTasks => Set<TodoTask>();
    public DbSet<TodoComment> TodoComments => Set<TodoComment>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
    public DbSet<ActivityStatistic> ActivityStatistics => Set<ActivityStatistic>();
    public DbSet<AuthenticationToken> AuthenticationTokens => Set<AuthenticationToken>();
    public DbSet<SystemConfig> SystemConfigs => Set<SystemConfig>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<NotificationSetting> NotificationSettings => Set<NotificationSetting>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<DirectMessage> DirectMessages => Set<DirectMessage>();
    public DbSet<TodoChecklist> TodoChecklists => Set<TodoChecklist>();
    public DbSet<TodoAttachment> TodoAttachments => Set<TodoAttachment>();
    public DbSet<TodoHistory> TodoHistories => Set<TodoHistory>();
    public DbSet<TodoRecurringTask> TodoRecurringTasks => Set<TodoRecurringTask>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Milestone> Milestones => Set<Milestone>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<TodoReminder> TodoReminders => Set<TodoReminder>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<Holiday> Holidays => Set<Holiday>();
    public DbSet<TodoTimeTracking> TodoTimeTrackings => Set<TodoTimeTracking>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<PeerFeedback> PeerFeedbacks => Set<PeerFeedback>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<ResourceBooking> ResourceBookings => Set<ResourceBooking>();
    public DbSet<Documentation> Documentations => Set<Documentation>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketResponse> TicketResponses => Set<TicketResponse>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<PaymentHistory> PaymentHistories => Set<PaymentHistory>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<DiscountCode> DiscountCodes => Set<DiscountCode>();
    public DbSet<DiscountUsage> DiscountUsages => Set<DiscountUsage>();
    public DbSet<UsageQuota> UsageQuotas => Set<UsageQuota>();
    public DbSet<PremiumFeature> PremiumFeatures => Set<PremiumFeature>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("todoapp");

        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("users");
            builder.HasKey(u => u.UserId);
            builder.Property(u => u.UserId).HasColumnName("user_id");
            builder.Property(u => u.Username).HasMaxLength(50).IsRequired().HasColumnName("username");
            builder.Property(u => u.Email).HasMaxLength(100).IsRequired().HasColumnName("email");
            builder.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired().HasColumnName("password_hash");
            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired().HasColumnName("full_name");
            builder.Property(u => u.Phone).HasMaxLength(20).HasColumnName("phone");
            builder.Property(u => u.AvatarUrl).HasMaxLength(255).HasColumnName("avatar_url");
            builder.Property(u => u.Department).HasMaxLength(100).HasColumnName("department");
            builder.Property(u => u.Position).HasMaxLength(100).HasColumnName("position");
            builder.Property(u => u.Status).HasDefaultValue((short)1);
            builder.Property(u => u.CreatedAt).HasColumnName("created_at");
            builder.Property(u => u.UpdatedAt).HasColumnName("updated_at");
            builder.Property(u => u.LastLogin).HasColumnName("last_login");
        });

        modelBuilder.Entity<TodoCategory>(builder =>
        {
            builder.ToTable("todo_categories");
            builder.HasKey(c => c.CategoryId);
            builder.Property(c => c.CategoryId).HasColumnName("category_id");
            builder.Property(c => c.CategoryName).HasMaxLength(100).IsRequired().HasColumnName("category_name");
            builder.Property(c => c.ColorCode).HasMaxLength(7).HasColumnName("color_code");
            builder.Property(c => c.CreatedAt).HasColumnName("created_at");
            // Bảng todo_categories hiện không có cột updated_at, nên bỏ mapping UpdatedAt để tránh lỗi MySQL
            builder.Ignore(c => c.UpdatedAt);
        });

        modelBuilder.Entity<TodoTask>(builder =>
        {
            builder.ToTable("todo_tasks");
            builder.HasKey(t => t.TaskId);
            builder.Property(t => t.TaskId).HasColumnName("task_id");
            builder.Property(t => t.Title).HasMaxLength(200).IsRequired();
            builder.Property(t => t.Priority).HasDefaultValue((short)2);
            builder.Property(t => t.Status).HasDefaultValue((short)1);
            builder.Property(t => t.ProgressPercentage).HasDefaultValue(0).HasColumnName("progress_percentage");
            builder.Property(t => t.CategoryId).HasColumnName("category_id");
            builder.Property(t => t.ProjectId).HasColumnName("project_id");
            builder.Property(t => t.CreatedBy).HasColumnName("created_by");
            builder.Property(t => t.AssignedTo).HasColumnName("assigned_to");
            builder.Property(t => t.StartDate).HasColumnName("start_date");
            builder.Property(t => t.DueDate).HasColumnName("due_date");
            builder.Property(t => t.CompletedAt).HasColumnName("completed_at");
            builder.Property(t => t.EstimatedHours).HasPrecision(10, 2).HasColumnName("estimated_hours");
            builder.Property(t => t.ActualHours).HasPrecision(10, 2).HasColumnName("actual_hours");
            builder.Property(t => t.Tags).HasColumnName("tags");
            builder.Property(t => t.IsRecurring).HasColumnName("is_recurring");
            builder.Property(t => t.ParentTaskId).HasColumnName("parent_task_id");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");
            builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");

            builder.HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.CreatedByUser)
                .WithMany(u => u.CreatedTasks)
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.AssignedToUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.ParentTask)
                .WithMany(t => t.SubTasks)
                .HasForeignKey(t => t.ParentTaskId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TodoComment>(builder =>
        {
            builder.ToTable("todo_comments");
            builder.HasKey(c => c.CommentId);
            builder.Property(c => c.CommentId).HasColumnName("comment_id");
            builder.Property(c => c.Content).IsRequired();
            builder.Property(c => c.TaskId).HasColumnName("task_id");
            builder.Property(c => c.UserId).HasColumnName("user_id");
            builder.Property(c => c.ParentCommentId).HasColumnName("parent_comment_id");
            builder.Property(c => c.CreatedAt).HasColumnName("created_at");
            builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

            builder.HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserProfile>(builder =>
        {
            builder.ToTable("user_profiles");
            builder.HasKey(p => p.ProfileId);
            builder.Property(p => p.ProfileId).HasColumnName("profile_id");
            builder.Property(p => p.UserId).HasColumnName("user_id");
            builder.Property(p => p.Bio).HasColumnName("bio");
            builder.Property(p => p.Skills).HasColumnName("skills");
            builder.Property(p => p.Timezone).HasColumnName("timezone");
            builder.Property(p => p.Language).HasColumnName("language");
            builder.Property(p => p.DateOfBirth).HasColumnName("date_of_birth");
            builder.Property(p => p.Address).HasColumnName("address");
            builder.Property(p => p.EmergencyContact).HasColumnName("emergency_contact");
            // Bảng user_profiles hiện không có cột created_at và updated_at, nên bỏ mapping để tránh lỗi MySQL
            builder.Ignore(p => p.CreatedAt);
            builder.Ignore(p => p.UpdatedAt);
        });

        modelBuilder.Entity<LoginHistory>(builder =>
        {
            builder.ToTable("login_history");
            builder.HasKey(l => l.HistoryId);
            builder.Property(l => l.HistoryId).HasColumnName("history_id");
            builder.Property(l => l.UserId).HasColumnName("user_id");
            builder.Property(l => l.LoginTime).HasColumnName("login_time");
            builder.Property(l => l.IpAddress).HasColumnName("ip_address");
            builder.Property(l => l.DeviceInfo).HasColumnName("device_info");
            builder.Property(l => l.Browser).HasColumnName("browser");
            builder.Property(l => l.LoginStatus).HasColumnName("login_status");
        });

        modelBuilder.Entity<ActivityStatistic>(builder =>
        {
            builder.ToTable("activity_statistics");
            builder.HasKey(a => a.StatId);
            builder.Property(a => a.StatId).HasColumnName("stat_id");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.Property(a => a.Date).HasColumnName("date");
            builder.Property(a => a.TasksCompleted).HasColumnName("tasks_completed");
            builder.Property(a => a.TasksCreated).HasColumnName("tasks_created");
            builder.Property(a => a.HoursWorked).HasColumnName("hours_worked");
            builder.Property(a => a.CommentsPosted).HasColumnName("comments_posted");
            builder.Property(a => a.FilesUploaded).HasColumnName("files_uploaded");
            builder.Property(a => a.ProductivityScore).HasColumnName("productivity_score");
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<AuthenticationToken>(builder =>
        {
            builder.ToTable("authentication_tokens");
            builder.HasKey(t => t.TokenId);
            builder.Property(t => t.TokenId).HasColumnName("token_id");
            builder.Property(t => t.UserId).HasColumnName("user_id");
            builder.Property(t => t.Token).HasColumnName("token");
            builder.Property(t => t.TokenType).HasColumnName("token_type");
            builder.Property(t => t.ExpiresAt).HasColumnName("expires_at");
            builder.Property(t => t.IsRevoked).HasColumnName("is_revoked");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<SystemConfig>(builder =>
        {
            builder.ToTable("system_configs");
            builder.HasKey(c => c.ConfigId);
            builder.Property(c => c.ConfigId).HasColumnName("config_id");
            builder.Property(c => c.ConfigKey).HasColumnName("config_key");
            builder.Property(c => c.ConfigValue).HasColumnName("config_value");
            builder.Property(c => c.Description).HasColumnName("description");
            builder.Property(c => c.DataType).HasColumnName("data_type");
            builder.Property(c => c.IsPublic).HasColumnName("is_public");
            builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
            builder.Property(c => c.UpdatedBy).HasColumnName("updated_by");
        });

        modelBuilder.Entity<AuditLog>(builder =>
        {
            builder.ToTable("audit_logs");
            builder.HasKey(a => a.LogId);
            builder.Property(a => a.LogId).HasColumnName("log_id");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.Property(a => a.ActionType).HasColumnName("action_type");
            builder.Property(a => a.TableName).HasColumnName("table_name");
            builder.Property(a => a.RecordId).HasColumnName("record_id");
            builder.Property(a => a.OldValue).HasColumnName("old_value");
            builder.Property(a => a.NewValue).HasColumnName("new_value");
            builder.Property(a => a.IpAddress).HasColumnName("ip_address");
            builder.Property(a => a.UserAgent).HasColumnName("user_agent");
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Role>(builder =>
        {
            builder.ToTable("roles");
            builder.HasKey(r => r.RoleId);
            builder.Property(r => r.RoleId).HasColumnName("role_id");
            builder.Property(r => r.RoleName).HasColumnName("role_name");
            builder.Property(r => r.Description).HasColumnName("description");
            builder.Property(r => r.IsSystemRole).HasColumnName("is_system_role");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Permission>(builder =>
        {
            builder.ToTable("permissions");
            builder.HasKey(p => p.PermissionId);
            builder.Property(p => p.PermissionId).HasColumnName("permission_id");
            builder.Property(p => p.PermissionName).HasColumnName("permission_name");
            builder.Property(p => p.Resource).HasColumnName("resource");
            builder.Property(p => p.Action).HasColumnName("action");
            builder.Property(p => p.Description).HasColumnName("description");
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<RolePermission>(builder =>
        {
            builder.ToTable("role_permissions");
            builder.HasKey(rp => rp.RolePermissionId);
            builder.Property(rp => rp.RolePermissionId).HasColumnName("role_permission_id");
            builder.Property(rp => rp.RoleId).HasColumnName("role_id");
            builder.Property(rp => rp.PermissionId).HasColumnName("permission_id");
            builder.Property(rp => rp.GrantedAt).HasColumnName("granted_at");
        });

        modelBuilder.Entity<UserRole>(builder =>
        {
            builder.ToTable("user_roles");
            builder.HasKey(ur => ur.UserRoleId);
            builder.Property(ur => ur.UserRoleId).HasColumnName("user_role_id");
            builder.Property(ur => ur.UserId).HasColumnName("user_id");
            builder.Property(ur => ur.RoleId).HasColumnName("role_id");
            builder.Property(ur => ur.AssignedBy).HasColumnName("assigned_by");
            builder.Property(ur => ur.AssignedAt).HasColumnName("assigned_at");
        });

        modelBuilder.Entity<NotificationSetting>(builder =>
        {
            builder.ToTable("notification_settings");
            builder.HasKey(n => n.SettingId);
            builder.Property(n => n.SettingId).HasColumnName("setting_id");
            builder.Property(n => n.UserId).HasColumnName("user_id");
            builder.Property(n => n.EmailNotification).HasColumnName("email_notification");
            builder.Property(n => n.PushNotification).HasColumnName("push_notification");
            builder.Property(n => n.TaskAssigned).HasColumnName("task_assigned");
            builder.Property(n => n.TaskDueDate).HasColumnName("task_due_date");
            builder.Property(n => n.TaskComment).HasColumnName("task_comment");
            builder.Property(n => n.TaskStatusChange).HasColumnName("task_status_change");
            builder.Property(n => n.MentionNotification).HasColumnName("mention_notification");
            builder.Property(n => n.DailySummary).HasColumnName("daily_summary");
        });

        modelBuilder.Entity<Notification>(builder =>
        {
            builder.ToTable("notifications");
            builder.HasKey(n => n.NotificationId);
            builder.Property(n => n.NotificationId).HasColumnName("notification_id");
            builder.Property(n => n.UserId).HasColumnName("user_id");
            builder.Property(n => n.Title).HasColumnName("title");
            builder.Property(n => n.Content).HasColumnName("content");
            builder.Property(n => n.NotificationType).HasColumnName("notification_type");
            builder.Property(n => n.ReferenceType).HasColumnName("reference_type");
            builder.Property(n => n.ReferenceId).HasColumnName("reference_id");
            builder.Property(n => n.IsRead).HasColumnName("is_read");
            builder.Property(n => n.ReadAt).HasColumnName("read_at");
            builder.Property(n => n.Priority).HasColumnName("priority");
            builder.Property(n => n.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<DirectMessage>(builder =>
        {
            builder.ToTable("direct_messages");
            builder.HasKey(m => m.MessageId);
            builder.Property(m => m.MessageId).HasColumnName("message_id");
            builder.Property(m => m.SenderId).HasColumnName("sender_id");
            builder.Property(m => m.ReceiverId).HasColumnName("receiver_id");
            builder.Property(m => m.Content).HasColumnName("content");
            builder.Property(m => m.IsRead).HasColumnName("is_read");
            builder.Property(m => m.ReadAt).HasColumnName("read_at");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<TodoChecklist>(builder =>
        {
            builder.ToTable("todo_checklists");
            builder.HasKey(c => c.ChecklistId);
            builder.Property(c => c.ChecklistId).HasColumnName("checklist_id");
            builder.Property(c => c.TaskId).HasColumnName("task_id");
            builder.Property(c => c.ItemTitle).HasColumnName("item_title");
            builder.Property(c => c.IsCompleted).HasColumnName("is_completed");
            builder.Property(c => c.CompletedBy).HasColumnName("completed_by");
            builder.Property(c => c.CompletedAt).HasColumnName("completed_at");
            builder.Property(c => c.OrderIndex).HasColumnName("order_index");
            builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<TodoAttachment>(builder =>
        {
            builder.ToTable("todo_attachments");
            builder.HasKey(a => a.AttachmentId);
            builder.Property(a => a.AttachmentId).HasColumnName("attachment_id");
            builder.Property(a => a.TaskId).HasColumnName("task_id");
            builder.Property(a => a.FileName).HasColumnName("file_name");
            builder.Property(a => a.FilePath).HasColumnName("file_path");
            builder.Property(a => a.FileSize).HasColumnName("file_size");
            builder.Property(a => a.FileType).HasColumnName("file_type");
            builder.Property(a => a.UploadedBy).HasColumnName("uploaded_by");
            builder.Property(a => a.UploadedAt).HasColumnName("uploaded_at");
        });

        modelBuilder.Entity<TodoHistory>(builder =>
        {
            builder.ToTable("todo_history");
            builder.HasKey(h => h.HistoryId);
            builder.Property(h => h.HistoryId).HasColumnName("history_id");
            builder.Property(h => h.TaskId).HasColumnName("task_id");
            builder.Property(h => h.ChangedBy).HasColumnName("changed_by");
            builder.Property(h => h.FieldName).HasColumnName("field_name");
            builder.Property(h => h.OldValue).HasColumnName("old_value");
            builder.Property(h => h.NewValue).HasColumnName("new_value");
            builder.Property(h => h.ChangeType).HasColumnName("change_type");
            builder.Property(h => h.ChangedAt).HasColumnName("changed_at");
        });

        modelBuilder.Entity<TodoRecurringTask>(builder =>
        {
            builder.ToTable("todo_recurring_tasks");
            builder.HasKey(r => r.RecurringId);
            builder.Property(r => r.RecurringId).HasColumnName("recurring_id");
            builder.Property(r => r.TaskId).HasColumnName("task_id");
            builder.Property(r => r.RecurrencePattern).HasColumnName("recurrence_pattern");
            builder.Property(r => r.RecurrenceInterval).HasColumnName("recurrence_interval");
            builder.Property(r => r.RecurrenceDays).HasColumnName("recurrence_days");
            builder.Property(r => r.RecurrenceEndDate).HasColumnName("recurrence_end_date");
            builder.Property(r => r.LastGeneratedDate).HasColumnName("last_generated_date");
        });

        modelBuilder.Entity<Project>(builder =>
        {
            builder.ToTable("projects");
            builder.HasKey(p => p.ProjectId);
            builder.Property(p => p.ProjectId).HasColumnName("project_id");
            builder.Property(p => p.ProjectName).HasColumnName("project_name");
            builder.Property(p => p.Description).HasColumnName("description");
            builder.Property(p => p.ProjectCode).HasColumnName("project_code");
            builder.Property(p => p.ManagerId).HasColumnName("manager_id");
            builder.Property(p => p.Status).HasColumnName("status");
            builder.Property(p => p.Priority).HasColumnName("priority");
            builder.Property(p => p.StartDate).HasColumnName("start_date");
            builder.Property(p => p.EndDate).HasColumnName("end_date");
            builder.Property(p => p.Budget).HasColumnName("budget");
            builder.Property(p => p.ProgressPercentage).HasColumnName("progress_percentage");
            builder.Property(p => p.ColorCode).HasColumnName("color_code");
            builder.Property(p => p.IsArchived).HasColumnName("is_archived");
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");
            builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<ProjectMember>(builder =>
        {
            builder.ToTable("project_members");
            builder.HasKey(m => m.MemberId);
            builder.Property(m => m.MemberId).HasColumnName("member_id");
            builder.Property(m => m.ProjectId).HasColumnName("project_id");
            builder.Property(m => m.UserId).HasColumnName("user_id");
            builder.Property(m => m.RoleInProject).HasColumnName("role_in_project");
            builder.Property(m => m.JoinedAt).HasColumnName("joined_at");

            builder.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Project)
                .WithMany()
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Team>(builder =>
        {
            builder.ToTable("teams");
            builder.HasKey(t => t.TeamId);
            builder.Property(t => t.TeamId).HasColumnName("team_id");
            builder.Property(t => t.TeamName).HasColumnName("team_name");
            builder.Property(t => t.Description).HasColumnName("description");
            builder.Property(t => t.ProjectId).HasColumnName("project_id");
            builder.Property(t => t.TeamLeaderId).HasColumnName("team_leader_id");
            builder.Property(t => t.Department).HasColumnName("department");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");

            builder.HasOne(t => t.Project)
                .WithMany()
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TeamMember>(builder =>
        {
            builder.ToTable("team_members");
            builder.HasKey(tm => tm.TeamMemberId);
            builder.Property(tm => tm.TeamMemberId).HasColumnName("team_member_id");
            builder.Property(tm => tm.TeamId).HasColumnName("team_id");
            builder.Property(tm => tm.UserId).HasColumnName("user_id");
            builder.Property(tm => tm.JoinedAt).HasColumnName("joined_at");
        });

        modelBuilder.Entity<Milestone>(builder =>
        {
            builder.ToTable("milestones");
            builder.HasKey(m => m.MilestoneId);
            builder.Property(m => m.MilestoneId).HasColumnName("milestone_id");
            builder.Property(m => m.ProjectId).HasColumnName("project_id");
            builder.Property(m => m.Title).HasColumnName("title");
            builder.Property(m => m.Description).HasColumnName("description");
            builder.Property(m => m.DueDate).HasColumnName("due_date");
            builder.Property(m => m.Status).HasColumnName("status");
            builder.Property(m => m.CompletedAt).HasColumnName("completed_at");
            builder.Property(m => m.CreatedBy).HasColumnName("created_by");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Report>(builder =>
        {
            builder.ToTable("reports");
            builder.HasKey(r => r.ReportId);
            builder.Property(r => r.ReportId).HasColumnName("report_id");
            builder.Property(r => r.ReportName).HasColumnName("report_name");
            builder.Property(r => r.ReportType).HasColumnName("report_type");
            builder.Property(r => r.CreatedBy).HasColumnName("created_by");
            builder.Property(r => r.ProjectId).HasColumnName("project_id");
            builder.Property(r => r.DateFrom).HasColumnName("date_from");
            builder.Property(r => r.DateTo).HasColumnName("date_to");
            builder.Property(r => r.Content).HasColumnName("content");
            builder.Property(r => r.FilePath).HasColumnName("file_path");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<CalendarEvent>(builder =>
        {
            builder.ToTable("calendar_events");
            builder.HasKey(e => e.EventId);
            builder.Property(e => e.EventId).HasColumnName("event_id");
            builder.Property(e => e.UserId).HasColumnName("user_id");
            builder.Property(e => e.Title).HasColumnName("title");
            builder.Property(e => e.Description).HasColumnName("description");
            builder.Property(e => e.EventType).HasColumnName("event_type");
            builder.Property(e => e.StartTime).HasColumnName("start_time");
            builder.Property(e => e.EndTime).HasColumnName("end_time");
            builder.Property(e => e.Location).HasColumnName("location");
            builder.Property(e => e.IsAllDay).HasColumnName("is_all_day");
            builder.Property(e => e.RecurrencePattern).HasColumnName("recurrence_pattern");
            builder.Property(e => e.ColorCode).HasColumnName("color_code");
            builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<TodoReminder>(builder =>
        {
            builder.ToTable("todo_reminders");
            builder.HasKey(r => r.ReminderId);
            builder.Property(r => r.ReminderId).HasColumnName("reminder_id");
            builder.Property(r => r.TaskId).HasColumnName("task_id");
            builder.Property(r => r.UserId).HasColumnName("user_id");
            builder.Property(r => r.ReminderTime).HasColumnName("reminder_time");
            builder.Property(r => r.ReminderType).HasColumnName("reminder_type");
            builder.Property(r => r.Message).HasColumnName("message");
            builder.Property(r => r.IsSent).HasColumnName("is_sent");
            builder.Property(r => r.SentAt).HasColumnName("sent_at");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<WorkSchedule>(builder =>
        {
            builder.ToTable("work_schedules");
            builder.HasKey(s => s.ScheduleId);
            builder.Property(s => s.ScheduleId).HasColumnName("schedule_id");
            builder.Property(s => s.UserId).HasColumnName("user_id");
            builder.Property(s => s.ScheduleName).HasColumnName("schedule_name");
            builder.Property(s => s.DayOfWeek).HasColumnName("day_of_week");
            builder.Property(s => s.StartTime).HasColumnName("start_time");
            builder.Property(s => s.EndTime).HasColumnName("end_time");
            builder.Property(s => s.IsWorkingDay).HasColumnName("is_working_day");
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Holiday>(builder =>
        {
            builder.ToTable("holidays");
            builder.HasKey(h => h.HolidayId);
            builder.Property(h => h.HolidayId).HasColumnName("holiday_id");
            builder.Property(h => h.HolidayName).HasColumnName("holiday_name");
            builder.Property(h => h.HolidayDate).HasColumnName("holiday_date");
            builder.Property(h => h.IsRecurring).HasColumnName("is_recurring");
            builder.Property(h => h.Description).HasColumnName("description");
            builder.Property(h => h.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<TodoTimeTracking>(builder =>
        {
            builder.ToTable("todo_time_tracking");
            builder.HasKey(t => t.TrackingId);
            builder.Property(t => t.TrackingId).HasColumnName("tracking_id");
            builder.Property(t => t.TaskId).HasColumnName("task_id");
            builder.Property(t => t.UserId).HasColumnName("user_id");
            builder.Property(t => t.StartTime).HasColumnName("start_time");
            builder.Property(t => t.EndTime).HasColumnName("end_time");
            builder.Property(t => t.DurationMinutes).HasColumnName("duration_minutes");
            builder.Property(t => t.Description).HasColumnName("description");
            builder.Property(t => t.IsBillable).HasColumnName("is_billable");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<PerformanceReview>(builder =>
        {
            builder.ToTable("performance_reviews");
            builder.HasKey(r => r.ReviewId);
            builder.Property(r => r.ReviewId).HasColumnName("review_id");
            builder.Property(r => r.UserId).HasColumnName("user_id");
            builder.Property(r => r.ReviewerId).HasColumnName("reviewer_id");
            builder.Property(r => r.ReviewPeriodStart).HasColumnName("review_period_start");
            builder.Property(r => r.ReviewPeriodEnd).HasColumnName("review_period_end");
            builder.Property(r => r.OverallRating).HasColumnName("overall_rating");
            builder.Property(r => r.ProductivityScore).HasColumnName("productivity_score");
            builder.Property(r => r.QualityScore).HasColumnName("quality_score");
            builder.Property(r => r.CollaborationScore).HasColumnName("collaboration_score");
            builder.Property(r => r.PunctualityScore).HasColumnName("punctuality_score");
            builder.Property(r => r.Strengths).HasColumnName("strengths");
            builder.Property(r => r.AreasForImprovement).HasColumnName("areas_for_improvement");
            builder.Property(r => r.Goals).HasColumnName("goals");
            builder.Property(r => r.Comments).HasColumnName("comments");
            builder.Property(r => r.Status).HasColumnName("status");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
            builder.Property(r => r.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<PeerFeedback>(builder =>
        {
            builder.ToTable("peer_feedback");
            builder.HasKey(p => p.FeedbackId);
            builder.Property(p => p.FeedbackId).HasColumnName("feedback_id");
            builder.Property(p => p.FromUserId).HasColumnName("from_user_id");
            builder.Property(p => p.ToUserId).HasColumnName("to_user_id");
            builder.Property(p => p.ProjectId).HasColumnName("project_id");
            builder.Property(p => p.Rating).HasColumnName("rating");
            builder.Property(p => p.FeedbackText).HasColumnName("feedback_text");
            builder.Property(p => p.IsAnonymous).HasColumnName("is_anonymous");
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Resource>(builder =>
        {
            builder.ToTable("resources");
            builder.HasKey(r => r.ResourceId);
            builder.Property(r => r.ResourceId).HasColumnName("resource_id");
            builder.Property(r => r.ResourceName).HasColumnName("resource_name");
            builder.Property(r => r.ResourceType).HasColumnName("resource_type");
            builder.Property(r => r.Description).HasColumnName("description");
            builder.Property(r => r.Location).HasColumnName("location");
            builder.Property(r => r.Quantity).HasColumnName("quantity");
            builder.Property(r => r.AvailableQuantity).HasColumnName("available_quantity");
            builder.Property(r => r.Status).HasColumnName("status");
            builder.Property(r => r.CreatedBy).HasColumnName("created_by");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
            builder.Property(r => r.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<ResourceBooking>(builder =>
        {
            builder.ToTable("resource_bookings");
            builder.HasKey(b => b.BookingId);
            builder.Property(b => b.BookingId).HasColumnName("booking_id");
            builder.Property(b => b.ResourceId).HasColumnName("resource_id");
            builder.Property(b => b.UserId).HasColumnName("user_id");
            builder.Property(b => b.ProjectId).HasColumnName("project_id");
            builder.Property(b => b.BookingDate).HasColumnName("booking_date");
            builder.Property(b => b.StartTime).HasColumnName("start_time");
            builder.Property(b => b.EndTime).HasColumnName("end_time");
            builder.Property(b => b.Quantity).HasColumnName("quantity");
            builder.Property(b => b.Purpose).HasColumnName("purpose");
            builder.Property(b => b.Status).HasColumnName("status");
            builder.Property(b => b.ApprovedBy).HasColumnName("approved_by");
            builder.Property(b => b.ApprovedAt).HasColumnName("approved_at");
            builder.Property(b => b.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Documentation>(builder =>
        {
            builder.ToTable("documentation");
            builder.HasKey(d => d.DocId);
            builder.Property(d => d.DocId).HasColumnName("doc_id");
            builder.Property(d => d.Title).HasColumnName("title");
            builder.Property(d => d.Content).HasColumnName("content");
            builder.Property(d => d.Category).HasColumnName("category");
            builder.Property(d => d.Tags).HasColumnName("tags");
            builder.Property(d => d.FilePath).HasColumnName("file_path");
            builder.Property(d => d.Version).HasColumnName("version");
            builder.Property(d => d.IsPublished).HasColumnName("is_published");
            builder.Property(d => d.ViewCount).HasColumnName("view_count");
            builder.Property(d => d.CreatedBy).HasColumnName("created_by");
            builder.Property(d => d.CreatedAt).HasColumnName("created_at");
            builder.Property(d => d.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Faq>(builder =>
        {
            builder.ToTable("faqs");
            builder.HasKey(f => f.FaqId);
            builder.Property(f => f.FaqId).HasColumnName("faq_id");
            builder.Property(f => f.Question).HasColumnName("question");
            builder.Property(f => f.Answer).HasColumnName("answer");
            builder.Property(f => f.Category).HasColumnName("category");
            builder.Property(f => f.OrderIndex).HasColumnName("order_index");
            builder.Property(f => f.ViewCount).HasColumnName("view_count");
            builder.Property(f => f.IsPublished).HasColumnName("is_published");
            builder.Property(f => f.CreatedBy).HasColumnName("created_by");
            builder.Property(f => f.CreatedAt).HasColumnName("created_at");
            builder.Property(f => f.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<SupportTicket>(builder =>
        {
            builder.ToTable("support_tickets");
            builder.HasKey(t => t.TicketId);
            builder.Property(t => t.TicketId).HasColumnName("ticket_id");
            builder.Property(t => t.TicketNumber).HasColumnName("ticket_number");
            builder.Property(t => t.UserId).HasColumnName("user_id");
            builder.Property(t => t.Subject).HasColumnName("subject");
            builder.Property(t => t.Description).HasColumnName("description");
            builder.Property(t => t.Priority).HasColumnName("priority");
            builder.Property(t => t.Status).HasColumnName("status");
            builder.Property(t => t.Category).HasColumnName("category");
            builder.Property(t => t.AssignedTo).HasColumnName("assigned_to");
            builder.Property(t => t.ResolvedAt).HasColumnName("resolved_at");
            builder.Property(t => t.ClosedAt).HasColumnName("closed_at");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");
            builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<TicketResponse>(builder =>
        {
            builder.ToTable("ticket_responses");
            builder.HasKey(r => r.ResponseId);
            builder.Property(r => r.ResponseId).HasColumnName("response_id");
            builder.Property(r => r.TicketId).HasColumnName("ticket_id");
            builder.Property(r => r.UserId).HasColumnName("user_id");
            builder.Property(r => r.ResponseText).HasColumnName("response_text");
            builder.Property(r => r.IsInternalNote).HasColumnName("is_internal_note");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<SubscriptionPlan>(builder =>
        {
            builder.ToTable("subscription_plans");
            builder.HasKey(p => p.PlanId);
            builder.Property(p => p.PlanId).HasColumnName("plan_id");
            builder.Property(p => p.PlanName).HasColumnName("plan_name");
            builder.Property(p => p.PlanType).HasColumnName("plan_type");
            builder.Property(p => p.Description).HasColumnName("description");
            builder.Property(p => p.PriceMonthly).HasColumnName("price_monthly");
            builder.Property(p => p.PriceYearly).HasColumnName("price_yearly");
            builder.Property(p => p.MaxUsers).HasColumnName("max_users");
            builder.Property(p => p.MaxProjects).HasColumnName("max_projects");
            builder.Property(p => p.MaxStorageGb).HasColumnName("max_storage_gb");
            builder.Property(p => p.MaxTasksPerProject).HasColumnName("max_tasks_per_project");
            builder.Property(p => p.Features).HasColumnName("features");
            builder.Property(p => p.IsActive).HasColumnName("is_active");
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");
            builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<UserSubscription>(builder =>
        {
            builder.ToTable("user_subscriptions");
            builder.HasKey(s => s.SubscriptionId);
            builder.Property(s => s.SubscriptionId).HasColumnName("subscription_id");
            builder.Property(s => s.UserId).HasColumnName("user_id");
            builder.Property(s => s.PlanId).HasColumnName("plan_id");
            builder.Property(s => s.BillingCycle).HasColumnName("billing_cycle");
            builder.Property(s => s.StartDate).HasColumnName("start_date");
            builder.Property(s => s.EndDate).HasColumnName("end_date");
            builder.Property(s => s.Status).HasColumnName("status");
            builder.Property(s => s.AutoRenew).HasColumnName("auto_renew");
            builder.Property(s => s.AmountPaid).HasColumnName("amount_paid");
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");
            builder.Property(s => s.CancelledAt).HasColumnName("cancelled_at");
        });

        modelBuilder.Entity<PaymentHistory>(builder =>
        {
            builder.ToTable("payment_history");
            builder.HasKey(p => p.PaymentId);
            builder.Property(p => p.PaymentId).HasColumnName("payment_id");
            builder.Property(p => p.SubscriptionId).HasColumnName("subscription_id");
            builder.Property(p => p.UserId).HasColumnName("user_id");
            builder.Property(p => p.Amount).HasColumnName("amount");
            builder.Property(p => p.Currency).HasColumnName("currency");
            builder.Property(p => p.PaymentMethod).HasColumnName("payment_method");
            builder.Property(p => p.TransactionId).HasColumnName("transaction_id");
            builder.Property(p => p.PaymentStatus).HasColumnName("payment_status");
            builder.Property(p => p.PaymentDate).HasColumnName("payment_date");
            builder.Property(p => p.InvoiceNumber).HasColumnName("invoice_number");
            builder.Property(p => p.Notes).HasColumnName("notes");
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Invoice>(builder =>
        {
            builder.ToTable("invoices");
            builder.HasKey(i => i.InvoiceId);
            builder.Property(i => i.InvoiceId).HasColumnName("invoice_id");
            builder.Property(i => i.InvoiceNumber).HasColumnName("invoice_number");
            builder.Property(i => i.UserId).HasColumnName("user_id");
            builder.Property(i => i.SubscriptionId).HasColumnName("subscription_id");
            builder.Property(i => i.PaymentId).HasColumnName("payment_id");
            builder.Property(i => i.InvoiceDate).HasColumnName("invoice_date");
            builder.Property(i => i.DueDate).HasColumnName("due_date");
            builder.Property(i => i.TotalAmount).HasColumnName("total_amount");
            builder.Property(i => i.TaxAmount).HasColumnName("tax_amount");
            builder.Property(i => i.DiscountAmount).HasColumnName("discount_amount");
            builder.Property(i => i.Status).HasColumnName("status");
            builder.Property(i => i.PaidDate).HasColumnName("paid_date");
            builder.Property(i => i.FilePath).HasColumnName("file_path");
            builder.Property(i => i.Notes).HasColumnName("notes");
            builder.Property(i => i.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<DiscountCode>(builder =>
        {
            builder.ToTable("discount_codes");
            builder.HasKey(d => d.DiscountId);
            builder.Property(d => d.DiscountId).HasColumnName("discount_id");
            builder.Property(d => d.Code).HasColumnName("code");
            builder.Property(d => d.Description).HasColumnName("description");
            builder.Property(d => d.DiscountType).HasColumnName("discount_type");
            builder.Property(d => d.DiscountValue).HasColumnName("discount_value");
            builder.Property(d => d.MinPurchaseAmount).HasColumnName("min_purchase_amount");
            builder.Property(d => d.MaxUsageCount).HasColumnName("max_usage_count");
            builder.Property(d => d.CurrentUsageCount).HasColumnName("current_usage_count");
            builder.Property(d => d.ValidFrom).HasColumnName("valid_from");
            builder.Property(d => d.ValidTo).HasColumnName("valid_to");
            builder.Property(d => d.IsActive).HasColumnName("is_active");
            builder.Property(d => d.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<DiscountUsage>(builder =>
        {
            builder.ToTable("discount_usage");
            builder.HasKey(u => u.UsageId);
            builder.Property(u => u.UsageId).HasColumnName("usage_id");
            builder.Property(u => u.DiscountId).HasColumnName("discount_id");
            builder.Property(u => u.UserId).HasColumnName("user_id");
            builder.Property(u => u.PaymentId).HasColumnName("payment_id");
            builder.Property(u => u.UsedAt).HasColumnName("used_at");
        });

        modelBuilder.Entity<UsageQuota>(builder =>
        {
            builder.ToTable("usage_quotas");
            builder.HasKey(q => q.QuotaId);
            builder.Property(q => q.QuotaId).HasColumnName("quota_id");
            builder.Property(q => q.UserId).HasColumnName("user_id");
            builder.Property(q => q.PlanId).HasColumnName("plan_id");
            builder.Property(q => q.PeriodStart).HasColumnName("period_start");
            builder.Property(q => q.PeriodEnd).HasColumnName("period_end");
            builder.Property(q => q.StorageUsedMb).HasColumnName("storage_used_mb");
            builder.Property(q => q.TasksCreated).HasColumnName("tasks_created");
            builder.Property(q => q.ProjectsCreated).HasColumnName("projects_created");
            builder.Property(q => q.ApiCallsCount).HasColumnName("api_calls_count");
            builder.Property(q => q.LastUpdated).HasColumnName("last_updated");
        });

        modelBuilder.Entity<PremiumFeature>(builder =>
        {
            builder.ToTable("premium_features");
            builder.HasKey(f => f.FeatureId);
            builder.Property(f => f.FeatureId).HasColumnName("feature_id");
            builder.Property(f => f.FeatureName).HasColumnName("feature_name");
            builder.Property(f => f.FeatureKey).HasColumnName("feature_key");
            builder.Property(f => f.Description).HasColumnName("description");
            builder.Property(f => f.IsActive).HasColumnName("is_active");
            builder.Property(f => f.RequiredPlanLevel).HasColumnName("required_plan_level");
            builder.Property(f => f.CreatedAt).HasColumnName("created_at");
        });
    }
}

