using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class PeerFeedback
{
    public int FeedbackId { get; set; }

    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    public int? ProjectId { get; set; }

    public int? Rating { get; set; }

    public string? FeedbackText { get; set; }

    public bool? IsAnonymous { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User FromUser { get; set; } = null!;

    public virtual Project? Project { get; set; }

    public virtual User ToUser { get; set; } = null!;
}
