using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class TicketResponse
{
    public int ResponseId { get; set; }

    public int TicketId { get; set; }

    public int UserId { get; set; }

    public string ResponseText { get; set; } = null!;

    public bool? IsInternalNote { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual SupportTicket Ticket { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
