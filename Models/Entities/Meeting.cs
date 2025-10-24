using System;
using System.Collections.Generic;

namespace BE_Schedule.Models.Entities;

public partial class Meeting
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = null!;

    public long MeetingNumber { get; set; }

    public string? Password { get; set; }

    public string? Topic { get; set; }

    public DateTime? StartTime { get; set; }

    public int? Duration { get; set; }

    public bool? HostVideo { get; set; }

    public bool? ParticipantVideo { get; set; }

    public bool? WaitingRoom { get; set; }

    public bool? JoinBeforeHost { get; set; }

    public string LeaveUrl { get; set; } = null!;

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual User User { get; set; } = null!;
}
