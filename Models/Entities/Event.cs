using System;
using System.Collections.Generic;

namespace BE_Schedule.Models.Entities;

public partial class Event
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Color { get; set; }

    public string? Location { get; set; }

    public Guid? MeetingId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Meeting? Meeting { get; set; }

    public virtual User User { get; set; } = null!;
}
