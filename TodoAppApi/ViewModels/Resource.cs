using System;
using System.Collections.Generic;

namespace TodoApp.Db.Models;

public partial class Resource
{
    public int ResourceId { get; set; }

    public string ResourceName { get; set; } = null!;

    public short? ResourceType { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public int? Quantity { get; set; }

    public int? AvailableQuantity { get; set; }

    public short? Status { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<ResourceBooking> ResourceBookings { get; set; } = new List<ResourceBooking>();
}
