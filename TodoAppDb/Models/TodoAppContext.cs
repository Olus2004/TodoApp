using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using TodoApp.Db.Models;


namespace TodoApp.Db;

public partial class TodoAppContext : DbContext
{
    public TodoAppContext()
    {
    }

    public TodoAppContext(DbContextOptions<TodoAppContext> options): base(options)
    {
    }

    public virtual DbSet<ActivityStatistic> ActivityStatistics { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AuthenticationToken> AuthenticationTokens { get; set; }

    public virtual DbSet<CalendarEvent> CalendarEvents { get; set; }

    public virtual DbSet<DirectMessage> DirectMessages { get; set; }

    public virtual DbSet<DiscountCode> DiscountCodes { get; set; }

    public virtual DbSet<DiscountUsage> DiscountUsages { get; set; }

    public virtual DbSet<Documentation> Documentations { get; set; }

    public virtual DbSet<Faq> Faqs { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<LoginHistory> LoginHistories { get; set; }

    public virtual DbSet<Milestone> Milestones { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationSetting> NotificationSettings { get; set; }

    public virtual DbSet<PaymentHistory> PaymentHistories { get; set; }

    public virtual DbSet<PeerFeedback> PeerFeedbacks { get; set; }

    public virtual DbSet<PerformanceReview> PerformanceReviews { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PersonalGoal> PersonalGoals { get; set; }

    public virtual DbSet<PremiumFeature> PremiumFeatures { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<ResourceBooking> ResourceBookings { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }

    public virtual DbSet<SupportTicket> SupportTickets { get; set; }

    public virtual DbSet<SystemConfig> SystemConfigs { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TeamMember> TeamMembers { get; set; }

    public virtual DbSet<TicketResponse> TicketResponses { get; set; }

    public virtual DbSet<TodoAttachment> TodoAttachments { get; set; }

    public virtual DbSet<TodoCategory> TodoCategories { get; set; }

    public virtual DbSet<TodoChecklist> TodoChecklists { get; set; }

    public virtual DbSet<TodoComment> TodoComments { get; set; }

    public virtual DbSet<TodoHistory> TodoHistories { get; set; }

    public virtual DbSet<TodoRecurringTask> TodoRecurringTasks { get; set; }

    public virtual DbSet<TodoReminder> TodoReminders { get; set; }

    public virtual DbSet<TodoTask> TodoTasks { get; set; }

    public virtual DbSet<TodoTimeTracking> TodoTimeTrackings { get; set; }

    public virtual DbSet<UsageQuota> UsageQuotas { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserSubscription> UserSubscriptions { get; set; }

    public virtual DbSet<WorkSchedule> WorkSchedules { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=todoapp;user=root;password=21112004@Hoang", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.1.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<ActivityStatistic>(entity =>
        {
            entity.HasKey(e => e.StatId).HasName("PRIMARY");

            entity.ToTable("activity_statistics");

            entity.HasIndex(e => e.Date, "idx_date");

            entity.HasIndex(e => new { e.UserId, e.Date }, "unique_user_date").IsUnique();

            entity.Property(e => e.StatId).HasColumnName("stat_id");
            entity.Property(e => e.CommentsPosted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("comments_posted");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.FilesUploaded)
                .HasDefaultValueSql("'0'")
                .HasColumnName("files_uploaded");
            entity.Property(e => e.HoursWorked)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("hours_worked");
            entity.Property(e => e.ProductivityScore).HasColumnName("productivity_score");
            entity.Property(e => e.TasksCompleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("tasks_completed");
            entity.Property(e => e.TasksCreated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("tasks_created");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ActivityStatistics)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("activity_statistics_ibfk_1");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PRIMARY");

            entity.ToTable("audit_logs");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => new { e.UserId, e.ActionType }, "idx_user_action");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.ActionType)
                .HasMaxLength(50)
                .HasColumnName("action_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(45)
                .HasColumnName("ip_address");
            entity.Property(e => e.NewValue)
                .HasColumnType("text")
                .HasColumnName("new_value");
            entity.Property(e => e.OldValue)
                .HasColumnType("text")
                .HasColumnName("old_value");
            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .HasColumnName("table_name");
            entity.Property(e => e.UserAgent)
                .HasMaxLength(255)
                .HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("audit_logs_ibfk_1");
        });

        modelBuilder.Entity<AuthenticationToken>(entity =>
        {
            entity.HasKey(e => e.TokenId).HasName("PRIMARY");

            entity.ToTable("authentication_tokens");

            entity.HasIndex(e => e.Token, "idx_token").HasAnnotation("MySql:IndexPrefixLength", new[] { 255 });

            entity.HasIndex(e => new { e.UserId, e.TokenType }, "idx_user_token");

            entity.Property(e => e.TokenId).HasColumnName("token_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt)
                .HasColumnType("datetime")
                .HasColumnName("expires_at");
            entity.Property(e => e.IsRevoked)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_revoked");
            entity.Property(e => e.Token)
                .HasMaxLength(500)
                .HasColumnName("token");
            entity.Property(e => e.TokenType).HasColumnName("token_type");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuthenticationTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("authentication_tokens_ibfk_1");
        });

        modelBuilder.Entity<CalendarEvent>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PRIMARY");

            entity.ToTable("calendar_events");

            entity.HasIndex(e => new { e.UserId, e.StartTime }, "idx_user_date");

            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .HasColumnName("color_code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.IsAllDay)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_all_day");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.RecurrencePattern).HasColumnName("recurrence_pattern");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.CalendarEvents)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("calendar_events_ibfk_1");
        });

        modelBuilder.Entity<DirectMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PRIMARY");

            entity.ToTable("direct_messages");

            entity.HasIndex(e => new { e.SenderId, e.ReceiverId, e.CreatedAt }, "idx_conversation");

            entity.HasIndex(e => e.ReceiverId, "receiver_id");

            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsRead)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_read");
            entity.Property(e => e.ReadAt)
                .HasColumnType("datetime")
                .HasColumnName("read_at");
            entity.Property(e => e.ReceiverId).HasColumnName("receiver_id");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");

            entity.HasOne(d => d.Receiver).WithMany(p => p.DirectMessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("direct_messages_ibfk_2");

            entity.HasOne(d => d.Sender).WithMany(p => p.DirectMessageSenders)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("direct_messages_ibfk_1");
        });

        modelBuilder.Entity<DiscountCode>(entity =>
        {
            entity.HasKey(e => e.DiscountId).HasName("PRIMARY");

            entity.ToTable("discount_codes");

            entity.HasIndex(e => e.Code, "code").IsUnique();

            entity.HasIndex(e => new { e.ValidFrom, e.ValidTo }, "idx_valid_dates");

            entity.Property(e => e.DiscountId).HasColumnName("discount_id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentUsageCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("current_usage_count");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.DiscountType).HasColumnName("discount_type");
            entity.Property(e => e.DiscountValue)
                .HasPrecision(10, 2)
                .HasColumnName("discount_value");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.MaxUsageCount).HasColumnName("max_usage_count");
            entity.Property(e => e.MinPurchaseAmount)
                .HasPrecision(10, 2)
                .HasColumnName("min_purchase_amount");
            entity.Property(e => e.ValidFrom).HasColumnName("valid_from");
            entity.Property(e => e.ValidTo).HasColumnName("valid_to");
        });

        modelBuilder.Entity<DiscountUsage>(entity =>
        {
            entity.HasKey(e => e.UsageId).HasName("PRIMARY");

            entity.ToTable("discount_usage");

            entity.HasIndex(e => e.DiscountId, "discount_id");

            entity.HasIndex(e => e.UserId, "idx_user");

            entity.HasIndex(e => e.PaymentId, "payment_id");

            entity.Property(e => e.UsageId).HasColumnName("usage_id");
            entity.Property(e => e.DiscountId).HasColumnName("discount_id");
            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.UsedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("used_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Discount).WithMany(p => p.DiscountUsages)
                .HasForeignKey(d => d.DiscountId)
                .HasConstraintName("discount_usage_ibfk_1");

            entity.HasOne(d => d.Payment).WithMany(p => p.DiscountUsages)
                .HasForeignKey(d => d.PaymentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("discount_usage_ibfk_3");

            entity.HasOne(d => d.User).WithMany(p => p.DiscountUsages)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("discount_usage_ibfk_2");
        });

        modelBuilder.Entity<Documentation>(entity =>
        {
            entity.HasKey(e => e.DocId).HasName("PRIMARY");

            entity.ToTable("documentation");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.Category, "idx_category");

            entity.HasIndex(e => new { e.Title, e.Content }, "idx_doc_fulltext").HasAnnotation("MySql:FullTextIndex", true);

            entity.HasIndex(e => e.IsPublished, "idx_published");

            entity.Property(e => e.DocId).HasColumnName("doc_id");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .HasColumnName("category");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("file_path");
            entity.Property(e => e.IsPublished)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_published");
            entity.Property(e => e.Tags)
                .HasMaxLength(255)
                .HasColumnName("tags");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.Version)
                .HasMaxLength(20)
                .HasDefaultValueSql("'1.0'")
                .HasColumnName("version");
            entity.Property(e => e.ViewCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("view_count");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Documentations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("documentation_ibfk_1");
        });

        modelBuilder.Entity<Faq>(entity =>
        {
            entity.HasKey(e => e.FaqId).HasName("PRIMARY");

            entity.ToTable("faqs");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.Category, "idx_category");

            entity.Property(e => e.FaqId).HasColumnName("faq_id");
            entity.Property(e => e.Answer)
                .HasColumnType("text")
                .HasColumnName("answer");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .HasColumnName("category");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.IsPublished)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_published");
            entity.Property(e => e.OrderIndex)
                .HasDefaultValueSql("'0'")
                .HasColumnName("order_index");
            entity.Property(e => e.Question)
                .HasColumnType("text")
                .HasColumnName("question");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.ViewCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("view_count");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Faqs)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("faqs_ibfk_1");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.HolidayId).HasName("PRIMARY");

            entity.ToTable("holidays");

            entity.HasIndex(e => e.HolidayDate, "idx_date");

            entity.Property(e => e.HolidayId).HasColumnName("holiday_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.HolidayDate).HasColumnName("holiday_date");
            entity.Property(e => e.HolidayName)
                .HasMaxLength(100)
                .HasColumnName("holiday_name");
            entity.Property(e => e.IsRecurring)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_recurring");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PRIMARY");

            entity.ToTable("invoices");

            entity.HasIndex(e => e.InvoiceDate, "idx_invoice_date");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.UserId, "idx_user");

            entity.HasIndex(e => e.InvoiceNumber, "invoice_number").IsUnique();

            entity.HasIndex(e => e.PaymentId, "payment_id");

            entity.HasIndex(e => e.SubscriptionId, "subscription_id");

            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DiscountAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("discount_amount");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("file_path");
            entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("invoice_number");
            entity.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.PaidDate).HasColumnName("paid_date");
            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tax_amount");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(10, 2)
                .HasColumnName("total_amount");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Payment).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.PaymentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("invoices_ibfk_3");

            entity.HasOne(d => d.Subscription).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.SubscriptionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("invoices_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("invoices_ibfk_1");
        });

        modelBuilder.Entity<LoginHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PRIMARY");

            entity.ToTable("login_history");

            entity.HasIndex(e => new { e.UserId, e.LoginTime }, "idx_user_login");

            entity.Property(e => e.HistoryId).HasColumnName("history_id");
            entity.Property(e => e.Browser)
                .HasMaxLength(100)
                .HasColumnName("browser");
            entity.Property(e => e.DeviceInfo)
                .HasMaxLength(255)
                .HasColumnName("device_info");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(45)
                .HasColumnName("ip_address");
            entity.Property(e => e.LoginStatus)
                .HasDefaultValueSql("'1'")
                .HasColumnName("login_status");
            entity.Property(e => e.LoginTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("login_time");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.LoginHistories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("login_history_ibfk_1");
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(e => e.MilestoneId).HasName("PRIMARY");

            entity.ToTable("milestones");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.DueDate, "idx_due_date");

            entity.HasIndex(e => e.ProjectId, "idx_project");

            entity.Property(e => e.MilestoneId).HasColumnName("milestone_id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("milestones_ibfk_1");

            entity.HasOne(d => d.Project).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_milestones_project");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PRIMARY");

            entity.ToTable("notifications");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => new { e.UserId, e.IsRead }, "idx_user_read");

            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsRead)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_read");
            entity.Property(e => e.NotificationType).HasColumnName("notification_type");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'2'")
                .HasColumnName("priority");
            entity.Property(e => e.ReadAt)
                .HasColumnType("datetime")
                .HasColumnName("read_at");
            entity.Property(e => e.ReferenceId).HasColumnName("reference_id");
            entity.Property(e => e.ReferenceType)
                .HasMaxLength(50)
                .HasColumnName("reference_type");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notifications_ibfk_1");
        });

        modelBuilder.Entity<NotificationSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PRIMARY");

            entity.ToTable("notification_settings");

            entity.HasIndex(e => e.UserId, "user_id").IsUnique();

            entity.Property(e => e.SettingId).HasColumnName("setting_id");
            entity.Property(e => e.DailySummary)
                .HasDefaultValueSql("'0'")
                .HasColumnName("daily_summary");
            entity.Property(e => e.EmailNotification)
                .HasDefaultValueSql("'1'")
                .HasColumnName("email_notification");
            entity.Property(e => e.MentionNotification)
                .HasDefaultValueSql("'1'")
                .HasColumnName("mention_notification");
            entity.Property(e => e.PushNotification)
                .HasDefaultValueSql("'1'")
                .HasColumnName("push_notification");
            entity.Property(e => e.TaskAssigned)
                .HasDefaultValueSql("'1'")
                .HasColumnName("task_assigned");
            entity.Property(e => e.TaskComment)
                .HasDefaultValueSql("'1'")
                .HasColumnName("task_comment");
            entity.Property(e => e.TaskDueDate)
                .HasDefaultValueSql("'1'")
                .HasColumnName("task_due_date");
            entity.Property(e => e.TaskStatusChange)
                .HasDefaultValueSql("'1'")
                .HasColumnName("task_status_change");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.NotificationSetting)
                .HasForeignKey<NotificationSetting>(d => d.UserId)
                .HasConstraintName("notification_settings_ibfk_1");
        });

        modelBuilder.Entity<PaymentHistory>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PRIMARY");

            entity.ToTable("payment_history");

            entity.HasIndex(e => e.TransactionId, "idx_transaction").IsUnique();

            entity.HasIndex(e => new { e.UserId, e.PaymentDate }, "idx_user_date");

            entity.HasIndex(e => e.SubscriptionId, "subscription_id");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'")
                .HasColumnName("currency");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("invoice_number");
            entity.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .HasColumnName("payment_date");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'1'")
                .HasColumnName("payment_status");
            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(100)
                .HasColumnName("transaction_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Subscription).WithMany(p => p.PaymentHistories)
                .HasForeignKey(d => d.SubscriptionId)
                .HasConstraintName("payment_history_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.PaymentHistories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("payment_history_ibfk_2");
        });

        modelBuilder.Entity<PeerFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PRIMARY");

            entity.ToTable("peer_feedback");

            entity.HasIndex(e => e.FromUserId, "from_user_id");

            entity.HasIndex(e => e.ToUserId, "idx_to_user");

            entity.HasIndex(e => e.ProjectId, "project_id");

            entity.Property(e => e.FeedbackId).HasColumnName("feedback_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.FeedbackText)
                .HasColumnType("text")
                .HasColumnName("feedback_text");
            entity.Property(e => e.FromUserId).HasColumnName("from_user_id");
            entity.Property(e => e.IsAnonymous)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_anonymous");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.ToUserId).HasColumnName("to_user_id");

            entity.HasOne(d => d.FromUser).WithMany(p => p.PeerFeedbackFromUsers)
                .HasForeignKey(d => d.FromUserId)
                .HasConstraintName("peer_feedback_ibfk_1");

            entity.HasOne(d => d.Project).WithMany(p => p.PeerFeedbacks)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("peer_feedback_ibfk_3");

            entity.HasOne(d => d.ToUser).WithMany(p => p.PeerFeedbackToUsers)
                .HasForeignKey(d => d.ToUserId)
                .HasConstraintName("peer_feedback_ibfk_2");
        });

        modelBuilder.Entity<PerformanceReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PRIMARY");

            entity.ToTable("performance_reviews");

            entity.HasIndex(e => new { e.UserId, e.ReviewPeriodStart }, "idx_user_period");

            entity.HasIndex(e => e.ReviewerId, "reviewer_id");

            entity.Property(e => e.ReviewId).HasColumnName("review_id");
            entity.Property(e => e.AreasForImprovement)
                .HasColumnType("text")
                .HasColumnName("areas_for_improvement");
            entity.Property(e => e.CollaborationScore).HasColumnName("collaboration_score");
            entity.Property(e => e.Comments)
                .HasColumnType("text")
                .HasColumnName("comments");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Goals)
                .HasColumnType("text")
                .HasColumnName("goals");
            entity.Property(e => e.OverallRating)
                .HasPrecision(3, 2)
                .HasColumnName("overall_rating");
            entity.Property(e => e.ProductivityScore).HasColumnName("productivity_score");
            entity.Property(e => e.PunctualityScore).HasColumnName("punctuality_score");
            entity.Property(e => e.QualityScore).HasColumnName("quality_score");
            entity.Property(e => e.ReviewPeriodEnd).HasColumnName("review_period_end");
            entity.Property(e => e.ReviewPeriodStart).HasColumnName("review_period_start");
            entity.Property(e => e.ReviewerId).HasColumnName("reviewer_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.Strengths)
                .HasColumnType("text")
                .HasColumnName("strengths");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Reviewer).WithMany(p => p.PerformanceReviewReviewers)
                .HasForeignKey(d => d.ReviewerId)
                .HasConstraintName("performance_reviews_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.PerformanceReviewUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("performance_reviews_ibfk_1");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PRIMARY");

            entity.ToTable("permissions");

            entity.HasIndex(e => e.PermissionName, "permission_name").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.PermissionName)
                .HasMaxLength(100)
                .HasColumnName("permission_name");
            entity.Property(e => e.Resource)
                .HasMaxLength(50)
                .HasColumnName("resource");
        });

        modelBuilder.Entity<PersonalGoal>(entity =>
        {
            entity.HasKey(e => e.GoalId).HasName("PRIMARY");

            entity.ToTable("personal_goals");

            entity.HasIndex(e => new { e.UserId, e.Status }, "idx_user_status");

            entity.Property(e => e.GoalId).HasColumnName("goal_id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentValue)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("current_value");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.GoalTitle)
                .HasMaxLength(200)
                .HasColumnName("goal_title");
            entity.Property(e => e.GoalType).HasColumnName("goal_type");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.TargetValue)
                .HasPrecision(10, 2)
                .HasColumnName("target_value");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("unit");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.PersonalGoals)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("personal_goals_ibfk_1");
        });

        modelBuilder.Entity<PremiumFeature>(entity =>
        {
            entity.HasKey(e => e.FeatureId).HasName("PRIMARY");

            entity.ToTable("premium_features");

            entity.HasIndex(e => e.FeatureKey, "feature_key").IsUnique();

            entity.Property(e => e.FeatureId).HasColumnName("feature_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.FeatureKey)
                .HasMaxLength(50)
                .HasColumnName("feature_key");
            entity.Property(e => e.FeatureName)
                .HasMaxLength(100)
                .HasColumnName("feature_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.RequiredPlanLevel).HasColumnName("required_plan_level");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PRIMARY");

            entity.ToTable("projects");

            entity.HasIndex(e => e.ManagerId, "idx_manager");

            entity.HasIndex(e => new { e.ProjectName, e.Description }, "idx_project_fulltext").HasAnnotation("MySql:FullTextIndex", true);

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.ProjectCode, "project_code").IsUnique();

            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Budget)
                .HasPrecision(15, 2)
                .HasColumnName("budget");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .HasColumnName("color_code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.IsArchived)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_archived");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'2'")
                .HasColumnName("priority");
            entity.Property(e => e.ProgressPercentage)
                .HasDefaultValueSql("'0'")
                .HasColumnName("progress_percentage");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("project_code");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .HasColumnName("project_name");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Manager).WithMany(p => p.Projects)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("projects_ibfk_1");
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(e => e.MemberId).HasName("PRIMARY");

            entity.ToTable("project_members");

            entity.HasIndex(e => e.ProjectId, "idx_project");

            entity.HasIndex(e => e.UserId, "idx_user");

            entity.HasIndex(e => new { e.ProjectId, e.UserId }, "unique_project_member").IsUnique();

            entity.Property(e => e.MemberId).HasColumnName("member_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("joined_at");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.RoleInProject)
                .HasMaxLength(50)
                .HasColumnName("role_in_project");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("project_members_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("project_members_ibfk_2");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PRIMARY");

            entity.ToTable("reports");

            entity.HasIndex(e => e.ProjectId, "fk_reports_project");

            entity.HasIndex(e => e.CreatedBy, "idx_created_by");

            entity.HasIndex(e => new { e.DateFrom, e.DateTo }, "idx_date_range");

            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DateFrom).HasColumnName("date_from");
            entity.Property(e => e.DateTo).HasColumnName("date_to");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("file_path");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.ReportName)
                .HasMaxLength(200)
                .HasColumnName("report_name");
            entity.Property(e => e.ReportType).HasColumnName("report_type");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Reports)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("reports_ibfk_1");

            entity.HasOne(d => d.Project).WithMany(p => p.Reports)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reports_project");
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.ResourceId).HasName("PRIMARY");

            entity.ToTable("resources");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.ResourceType, "idx_type");

            entity.Property(e => e.ResourceId).HasColumnName("resource_id");
            entity.Property(e => e.AvailableQuantity)
                .HasDefaultValueSql("'1'")
                .HasColumnName("available_quantity");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.Quantity)
                .HasDefaultValueSql("'1'")
                .HasColumnName("quantity");
            entity.Property(e => e.ResourceName)
                .HasMaxLength(200)
                .HasColumnName("resource_name");
            entity.Property(e => e.ResourceType).HasColumnName("resource_type");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Resources)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("resources_ibfk_1");
        });

        modelBuilder.Entity<ResourceBooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PRIMARY");

            entity.ToTable("resource_bookings");

            entity.HasIndex(e => e.ApprovedBy, "approved_by");

            entity.HasIndex(e => new { e.ResourceId, e.BookingDate }, "idx_resource_date");

            entity.HasIndex(e => e.UserId, "idx_user");

            entity.HasIndex(e => e.ProjectId, "project_id");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.ApprovedAt)
                .HasColumnType("datetime")
                .HasColumnName("approved_at");
            entity.Property(e => e.ApprovedBy).HasColumnName("approved_by");
            entity.Property(e => e.BookingDate).HasColumnName("booking_date");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Purpose)
                .HasColumnType("text")
                .HasColumnName("purpose");
            entity.Property(e => e.Quantity)
                .HasDefaultValueSql("'1'")
                .HasColumnName("quantity");
            entity.Property(e => e.ResourceId).HasColumnName("resource_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ResourceBookingApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("resource_bookings_ibfk_4");

            entity.HasOne(d => d.Project).WithMany(p => p.ResourceBookings)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("resource_bookings_ibfk_3");

            entity.HasOne(d => d.Resource).WithMany(p => p.ResourceBookings)
                .HasForeignKey(d => d.ResourceId)
                .HasConstraintName("resource_bookings_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.ResourceBookingUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("resource_bookings_ibfk_2");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "role_name").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IsSystemRole)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_system_role");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.RolePermissionId).HasName("PRIMARY");

            entity.ToTable("role_permissions");

            entity.HasIndex(e => e.PermissionId, "permission_id");

            entity.HasIndex(e => new { e.RoleId, e.PermissionId }, "unique_role_permission").IsUnique();

            entity.Property(e => e.RolePermissionId).HasColumnName("role_permission_id");
            entity.Property(e => e.GrantedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("granted_at");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("role_permissions_ibfk_2");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("role_permissions_ibfk_1");
        });

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PRIMARY");

            entity.ToTable("subscription_plans");

            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Features)
                .HasColumnType("text")
                .HasColumnName("features");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.MaxProjects).HasColumnName("max_projects");
            entity.Property(e => e.MaxStorageGb).HasColumnName("max_storage_gb");
            entity.Property(e => e.MaxTasksPerProject).HasColumnName("max_tasks_per_project");
            entity.Property(e => e.MaxUsers).HasColumnName("max_users");
            entity.Property(e => e.PlanName)
                .HasMaxLength(100)
                .HasColumnName("plan_name");
            entity.Property(e => e.PlanType).HasColumnName("plan_type");
            entity.Property(e => e.PriceMonthly)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("price_monthly");
            entity.Property(e => e.PriceYearly)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("price_yearly");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PRIMARY");

            entity.ToTable("support_tickets");

            entity.HasIndex(e => e.AssignedTo, "idx_assigned");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.UserId, "idx_user");

            entity.HasIndex(e => e.TicketNumber, "ticket_number").IsUnique();

            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.AssignedTo).HasColumnName("assigned_to");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.ClosedAt)
                .HasColumnType("datetime")
                .HasColumnName("closed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'2'")
                .HasColumnName("priority");
            entity.Property(e => e.ResolvedAt)
                .HasColumnType("datetime")
                .HasColumnName("resolved_at");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasMaxLength(200)
                .HasColumnName("subject");
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(50)
                .HasColumnName("ticket_number");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.SupportTicketAssignedToNavigations)
                .HasForeignKey(d => d.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("support_tickets_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.SupportTicketUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("support_tickets_ibfk_1");
        });

        modelBuilder.Entity<SystemConfig>(entity =>
        {
            entity.HasKey(e => e.ConfigId).HasName("PRIMARY");

            entity.ToTable("system_configs");

            entity.HasIndex(e => e.ConfigKey, "config_key").IsUnique();

            entity.HasIndex(e => e.UpdatedBy, "updated_by");

            entity.Property(e => e.ConfigId).HasColumnName("config_id");
            entity.Property(e => e.ConfigKey)
                .HasMaxLength(100)
                .HasColumnName("config_key");
            entity.Property(e => e.ConfigValue)
                .HasColumnType("text")
                .HasColumnName("config_value");
            entity.Property(e => e.DataType)
                .HasMaxLength(20)
                .HasColumnName("data_type");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IsPublic)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_public");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.SystemConfigs)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("system_configs_ibfk_1");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamId).HasName("PRIMARY");

            entity.ToTable("teams");

            entity.HasIndex(e => e.TeamLeaderId, "team_leader_id");

            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .HasColumnName("department");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.TeamLeaderId).HasColumnName("team_leader_id");
            entity.Property(e => e.TeamName)
                .HasMaxLength(100)
                .HasColumnName("team_name");

            entity.HasOne(d => d.TeamLeader).WithMany(p => p.Teams)
                .HasForeignKey(d => d.TeamLeaderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("teams_ibfk_1");
        });

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.HasKey(e => e.TeamMemberId).HasName("PRIMARY");

            entity.ToTable("team_members");

            entity.HasIndex(e => new { e.TeamId, e.UserId }, "unique_team_member").IsUnique();

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.TeamMemberId).HasColumnName("team_member_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("joined_at");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("team_members_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("team_members_ibfk_2");
        });

        modelBuilder.Entity<TicketResponse>(entity =>
        {
            entity.HasKey(e => e.ResponseId).HasName("PRIMARY");

            entity.ToTable("ticket_responses");

            entity.HasIndex(e => new { e.TicketId, e.CreatedAt }, "idx_ticket");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.ResponseId).HasColumnName("response_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsInternalNote)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_internal_note");
            entity.Property(e => e.ResponseText)
                .HasColumnType("text")
                .HasColumnName("response_text");
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketResponses)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("ticket_responses_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.TicketResponses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("ticket_responses_ibfk_2");
        });

        modelBuilder.Entity<TodoAttachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PRIMARY");

            entity.ToTable("todo_attachments");

            entity.HasIndex(e => e.TaskId, "idx_task");

            entity.HasIndex(e => e.UploadedBy, "uploaded_by");

            entity.Property(e => e.AttachmentId).HasColumnName("attachment_id");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("file_path");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.FileType)
                .HasMaxLength(50)
                .HasColumnName("file_type");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("uploaded_at");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoAttachments)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_attachments_ibfk_1");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.TodoAttachments)
                .HasForeignKey(d => d.UploadedBy)
                .HasConstraintName("todo_attachments_ibfk_2");
        });

        modelBuilder.Entity<TodoCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PRIMARY");

            entity.ToTable("todo_categories");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("category_name");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .HasColumnName("color_code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasColumnName("icon");
        });

        modelBuilder.Entity<TodoChecklist>(entity =>
        {
            entity.HasKey(e => e.ChecklistId).HasName("PRIMARY");

            entity.ToTable("todo_checklists");

            entity.HasIndex(e => e.CompletedBy, "completed_by");

            entity.HasIndex(e => e.TaskId, "idx_task");

            entity.Property(e => e.ChecklistId).HasColumnName("checklist_id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completed_at");
            entity.Property(e => e.CompletedBy).HasColumnName("completed_by");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_completed");
            entity.Property(e => e.ItemTitle)
                .HasMaxLength(200)
                .HasColumnName("item_title");
            entity.Property(e => e.OrderIndex)
                .HasDefaultValueSql("'0'")
                .HasColumnName("order_index");
            entity.Property(e => e.TaskId).HasColumnName("task_id");

            entity.HasOne(d => d.CompletedByNavigation).WithMany(p => p.TodoChecklists)
                .HasForeignKey(d => d.CompletedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("todo_checklists_ibfk_2");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoChecklists)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_checklists_ibfk_1");
        });

        modelBuilder.Entity<TodoComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PRIMARY");

            entity.ToTable("todo_comments");

            entity.HasIndex(e => new { e.TaskId, e.CreatedAt }, "idx_task_comment");

            entity.HasIndex(e => e.ParentCommentId, "parent_comment_id");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.CommentId).HasColumnName("comment_id");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsEdited)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_edited");
            entity.Property(e => e.ParentCommentId).HasColumnName("parent_comment_id");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment)
                .HasForeignKey(d => d.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("todo_comments_ibfk_3");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoComments)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_comments_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.TodoComments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("todo_comments_ibfk_2");
        });

        modelBuilder.Entity<TodoHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PRIMARY");

            entity.ToTable("todo_history");

            entity.HasIndex(e => e.ChangedBy, "changed_by");

            entity.HasIndex(e => new { e.TaskId, e.ChangedAt }, "idx_task_history");

            entity.Property(e => e.HistoryId).HasColumnName("history_id");
            entity.Property(e => e.ChangeType)
                .HasMaxLength(20)
                .HasColumnName("change_type");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.FieldName)
                .HasMaxLength(50)
                .HasColumnName("field_name");
            entity.Property(e => e.NewValue)
                .HasColumnType("text")
                .HasColumnName("new_value");
            entity.Property(e => e.OldValue)
                .HasColumnType("text")
                .HasColumnName("old_value");
            entity.Property(e => e.TaskId).HasColumnName("task_id");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.TodoHistories)
                .HasForeignKey(d => d.ChangedBy)
                .HasConstraintName("todo_history_ibfk_2");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoHistories)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_history_ibfk_1");
        });

        modelBuilder.Entity<TodoRecurringTask>(entity =>
        {
            entity.HasKey(e => e.RecurringId).HasName("PRIMARY");

            entity.ToTable("todo_recurring_tasks");

            entity.HasIndex(e => e.TaskId, "task_id");

            entity.Property(e => e.RecurringId).HasColumnName("recurring_id");
            entity.Property(e => e.LastGeneratedDate).HasColumnName("last_generated_date");
            entity.Property(e => e.RecurrenceDays)
                .HasMaxLength(50)
                .HasColumnName("recurrence_days");
            entity.Property(e => e.RecurrenceEndDate).HasColumnName("recurrence_end_date");
            entity.Property(e => e.RecurrenceInterval)
                .HasDefaultValueSql("'1'")
                .HasColumnName("recurrence_interval");
            entity.Property(e => e.RecurrencePattern).HasColumnName("recurrence_pattern");
            entity.Property(e => e.TaskId).HasColumnName("task_id");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoRecurringTasks)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_recurring_tasks_ibfk_1");
        });

        modelBuilder.Entity<TodoReminder>(entity =>
        {
            entity.HasKey(e => e.ReminderId).HasName("PRIMARY");

            entity.ToTable("todo_reminders");

            entity.HasIndex(e => new { e.ReminderTime, e.IsSent }, "idx_reminder_time");

            entity.HasIndex(e => e.TaskId, "task_id");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.ReminderId).HasColumnName("reminder_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsSent)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_sent");
            entity.Property(e => e.Message)
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.ReminderTime)
                .HasColumnType("datetime")
                .HasColumnName("reminder_time");
            entity.Property(e => e.ReminderType).HasColumnName("reminder_type");
            entity.Property(e => e.SentAt)
                .HasColumnType("datetime")
                .HasColumnName("sent_at");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoReminders)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_reminders_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.TodoReminders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("todo_reminders_ibfk_2");
        });

        modelBuilder.Entity<TodoTask>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PRIMARY");

            entity.ToTable("todo_tasks");

            entity.HasIndex(e => e.CategoryId, "category_id");

            entity.HasIndex(e => e.CreatedBy, "created_by");

            entity.HasIndex(e => e.ProjectId, "fk_tasks_project");

            entity.HasIndex(e => new { e.AssignedTo, e.Status }, "idx_assigned");

            entity.HasIndex(e => e.DueDate, "idx_due_date");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => new { e.Title, e.Description }, "idx_task_fulltext").HasAnnotation("MySql:FullTextIndex", true);

            entity.HasIndex(e => e.ParentTaskId, "parent_task_id");

            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.ActualHours)
                .HasPrecision(10, 2)
                .HasColumnName("actual_hours");
            entity.Property(e => e.AssignedTo).HasColumnName("assigned_to");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.EstimatedHours)
                .HasPrecision(10, 2)
                .HasColumnName("estimated_hours");
            entity.Property(e => e.IsRecurring)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_recurring");
            entity.Property(e => e.ParentTaskId).HasColumnName("parent_task_id");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'2'")
                .HasColumnName("priority");
            entity.Property(e => e.ProgressPercentage)
                .HasDefaultValueSql("'0'")
                .HasColumnName("progress_percentage");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.Tags)
                .HasMaxLength(255)
                .HasColumnName("tags");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.TodoTaskAssignedToNavigations)
                .HasForeignKey(d => d.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("todo_tasks_ibfk_3");

            entity.HasOne(d => d.Category).WithMany(p => p.TodoTasks)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("todo_tasks_ibfk_1");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TodoTaskCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("todo_tasks_ibfk_2");

            entity.HasOne(d => d.ParentTask).WithMany(p => p.InverseParentTask)
                .HasForeignKey(d => d.ParentTaskId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("todo_tasks_ibfk_4");

            entity.HasOne(d => d.Project).WithMany(p => p.TodoTasks)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_todo_tasks_project");
        });

        modelBuilder.Entity<TodoTimeTracking>(entity =>
        {
            entity.HasKey(e => e.TrackingId).HasName("PRIMARY");

            entity.ToTable("todo_time_tracking");

            entity.HasIndex(e => e.StartTime, "idx_date");

            entity.HasIndex(e => new { e.TaskId, e.UserId }, "idx_task_user");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.TrackingId).HasColumnName("tracking_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.IsBillable)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_billable");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Task).WithMany(p => p.TodoTimeTrackings)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("todo_time_tracking_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.TodoTimeTrackings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("todo_time_tracking_ibfk_2");
        });

        modelBuilder.Entity<UsageQuota>(entity =>
        {
            entity.HasKey(e => e.QuotaId).HasName("PRIMARY");

            entity.ToTable("usage_quotas");

            entity.HasIndex(e => new { e.PeriodStart, e.PeriodEnd }, "idx_period");

            entity.HasIndex(e => e.PlanId, "plan_id");

            entity.HasIndex(e => new { e.UserId, e.PeriodStart }, "unique_user_period").IsUnique();

            entity.Property(e => e.QuotaId).HasColumnName("quota_id");
            entity.Property(e => e.ApiCallsCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("api_calls_count");
            entity.Property(e => e.LastUpdated)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("last_updated");
            entity.Property(e => e.PeriodEnd).HasColumnName("period_end");
            entity.Property(e => e.PeriodStart).HasColumnName("period_start");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.ProjectsCreated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("projects_created");
            entity.Property(e => e.StorageUsedMb)
                .HasDefaultValueSql("'0'")
                .HasColumnName("storage_used_mb");
            entity.Property(e => e.TasksCreated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("tasks_created");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Plan).WithMany(p => p.UsageQuota)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("usage_quotas_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.UsageQuota)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("usage_quotas_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.Username, "username").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AvatarUrl)
                .HasMaxLength(255)
                .HasColumnName("avatar_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .HasColumnName("department");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.LastLogin)
                .HasColumnType("datetime")
                .HasColumnName("last_login");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Position)
                .HasMaxLength(100)
                .HasColumnName("position");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.ProfileId).HasName("PRIMARY");

            entity.ToTable("user_profiles");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.ProfileId).HasColumnName("profile_id");
            entity.Property(e => e.Address)
                .HasColumnType("text")
                .HasColumnName("address");
            entity.Property(e => e.Bio)
                .HasColumnType("text")
                .HasColumnName("bio");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.EmergencyContact)
                .HasMaxLength(255)
                .HasColumnName("emergency_contact");
            entity.Property(e => e.Language)
                .HasMaxLength(10)
                .HasDefaultValueSql("'vi'")
                .HasColumnName("language");
            entity.Property(e => e.Skills)
                .HasColumnType("text")
                .HasColumnName("skills");
            entity.Property(e => e.Timezone)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Asia/Ho_Chi_Minh'")
                .HasColumnName("timezone");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_profiles_ibfk_1");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("PRIMARY");

            entity.ToTable("user_roles");

            entity.HasIndex(e => e.AssignedBy, "assigned_by");

            entity.HasIndex(e => e.RoleId, "role_id");

            entity.HasIndex(e => new { e.UserId, e.RoleId }, "unique_user_role").IsUnique();

            entity.Property(e => e.UserRoleId).HasColumnName("user_role_id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("assigned_at");
            entity.Property(e => e.AssignedBy).HasColumnName("assigned_by");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.UserRoleAssignedByNavigations)
                .HasForeignKey(d => d.AssignedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("user_roles_ibfk_3");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("user_roles_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoleUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_roles_ibfk_1");
        });

        modelBuilder.Entity<UserSubscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PRIMARY");

            entity.ToTable("user_subscriptions");

            entity.HasIndex(e => e.EndDate, "idx_end_date");

            entity.HasIndex(e => new { e.UserId, e.Status }, "idx_user_status");

            entity.HasIndex(e => e.PlanId, "plan_id");

            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
            entity.Property(e => e.AmountPaid)
                .HasPrecision(10, 2)
                .HasColumnName("amount_paid");
            entity.Property(e => e.AutoRenew)
                .HasDefaultValueSql("'1'")
                .HasColumnName("auto_renew");
            entity.Property(e => e.BillingCycle).HasColumnName("billing_cycle");
            entity.Property(e => e.CancelledAt)
                .HasColumnType("datetime")
                .HasColumnName("cancelled_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Plan).WithMany(p => p.UserSubscriptions)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("user_subscriptions_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.UserSubscriptions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_subscriptions_ibfk_1");
        });

        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PRIMARY");

            entity.ToTable("work_schedules");

            entity.HasIndex(e => new { e.UserId, e.DayOfWeek }, "idx_user_day");

            entity.Property(e => e.ScheduleId).HasColumnName("schedule_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DayOfWeek).HasColumnName("day_of_week");
            entity.Property(e => e.EndTime)
                .HasColumnType("time")
                .HasColumnName("end_time");
            entity.Property(e => e.IsWorkingDay)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_working_day");
            entity.Property(e => e.ScheduleName)
                .HasMaxLength(100)
                .HasColumnName("schedule_name");
            entity.Property(e => e.StartTime)
                .HasColumnType("time")
                .HasColumnName("start_time");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.WorkSchedules)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("work_schedules_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
