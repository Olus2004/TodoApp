using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TodoAttachment
{
    public int AttachmentId { get; set; }

    public int TaskId { get; set; }

    public string FileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public int? FileSize { get; set; }

    public string? FileType { get; set; }

    public int UploadedBy { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual TodoTask Task { get; set; } = null!;

    public virtual User UploadedByNavigation { get; set; } = null!;
}
