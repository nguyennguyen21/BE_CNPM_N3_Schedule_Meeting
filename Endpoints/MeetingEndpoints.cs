// Endpoints/MeetingEndpoints.cs
using BE_Schedule.Data;
using BE_Schedule.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE_Schedule.Endpoints;

public static class MeetingEndpoints
{
    public static void MapMeetingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/meetings");

        group.MapGet("/", async (ApplicationDbContext context) =>
            await context.Meetings.AsNoTracking().Include(m => m.User).ToListAsync());

        group.MapGet("/{id:guid}", async (Guid id, ApplicationDbContext context) =>
        {
            var meeting = await context.Meetings
                .AsNoTracking()
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            return meeting is null ? Results.NotFound() : Results.Ok(meeting);
        });

        group.MapPost("/", async (Meeting meeting, ApplicationDbContext context) =>
        {
            if (string.IsNullOrWhiteSpace(meeting.Title))
                return Results.BadRequest("Title is required.");
            if (meeting.UserId == Guid.Empty)
                return Results.BadRequest("UserId is required.");
            if (string.IsNullOrWhiteSpace(meeting.LeaveUrl))
                return Results.BadRequest("LeaveUrl is required.");

            if (!await context.Users.AnyAsync(u => u.Id == meeting.UserId))
                return Results.BadRequest("User not found.");

            meeting.Id = Guid.NewGuid();
            meeting.CreatedAt = DateTime.UtcNow;
            context.Meetings.Add(meeting);
            await context.SaveChangesAsync();
            return Results.Created($"/api/meetings/{meeting.Id}", meeting);
        });

        group.MapPut("/{id:guid}", async (Guid id, Meeting m, ApplicationDbContext ctx) =>
        {
            if (id != m.Id) return Results.BadRequest("ID mismatch.");
            var existing = await ctx.Meetings.FindAsync(id);
            if (existing is null) return Results.NotFound();

            if (string.IsNullOrWhiteSpace(m.Title) || m.UserId == Guid.Empty || string.IsNullOrWhiteSpace(m.LeaveUrl))
                return Results.BadRequest("Invalid data.");

            if (!await ctx.Users.AnyAsync(u => u.Id == m.UserId))
                return Results.BadRequest("User not found.");

            existing.Title = m.Title;
            existing.UserId = m.UserId;
            existing.MeetingNumber = m.MeetingNumber;
            existing.Password = m.Password;
            existing.Topic = m.Topic;
            existing.StartTime = m.StartTime;
            existing.Duration = m.Duration;
            existing.HostVideo = m.HostVideo;
            existing.ParticipantVideo = m.ParticipantVideo;
            existing.WaitingRoom = m.WaitingRoom;
            existing.JoinBeforeHost = m.JoinBeforeHost;
            existing.LeaveUrl = m.LeaveUrl;
            existing.Status = m.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await ctx.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ApplicationDbContext ctx) =>
        {
            var meeting = await ctx.Meetings.FindAsync(id);
            if (meeting is null) return Results.NotFound();
            ctx.Meetings.Remove(meeting);
            await ctx.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}