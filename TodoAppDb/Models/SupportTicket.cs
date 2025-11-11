using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class SupportTicket
{
    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = null!;

    public int UserId { get; set; }

    public string Subject { get; set; } = null!;

    public string Description { get; set; } = null!;

    public short? Priority { get; set; }

    public short? Status { get; set; }

    public short? Category { get; set; }

    public int? AssignedTo { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? AssignedToNavigation { get; set; }

    public virtual ICollection<TicketResponse> TicketResponses { get; set; } = new List<TicketResponse>();

    public virtual User User { get; set; } = null!;
}
