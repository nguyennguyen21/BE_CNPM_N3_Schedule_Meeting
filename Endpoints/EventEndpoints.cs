// Endpoints/EventEndpoints.cs
using BE_Schedule.Data;
using BE_Schedule.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE_Schedule.Endpoints;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/events");

   // GET: /api/events
group.MapGet("/", async (ApplicationDbContext context) =>
    await context.Events
        .AsNoTracking()
        .Select(e => new {
            e.Id,
            e.Title,
            e.Description,
            e.StartDate,
            e.EndDate,
            e.StartTime,
            e.EndTime,
            e.Color,
            e.Location,
            e.MeetingId,
            e.UserId,
            e.CreatedAt,
            e.UpdatedAt,
           
            MeetingTitle = e.Meeting != null ? e.Meeting.Title : null
        })
        .ToListAsync());

// GET: /api/events/user/{userId}
group.MapGet("/user/{userId:guid}", async (Guid userId, ApplicationDbContext context) =>
{
    var events = await context.Events
        .AsNoTracking()
        .Where(e => e.UserId == userId)
        .Select(e => new {
            e.Id,
            e.Title,
            e.Description,
            e.StartDate,
            e.EndDate,
            e.StartTime,
            e.EndTime,
            e.Color,
            e.Location,
            e.MeetingId,
            e.UserId,
            e.CreatedAt,
            e.UpdatedAt,
        
            MeetingTitle = e.Meeting != null ? e.Meeting.Title : null
        })
        .ToListAsync();
    return Results.Ok(events);
});

// GET: /api/events/{id}
group.MapGet("/{id:guid}", async (Guid id, ApplicationDbContext context) =>
{
    var @event = await context.Events
        .AsNoTracking()
        .Where(e => e.Id == id)
        .Select(e => new {
            e.Id,
            e.Title,
            e.Description,
            e.StartDate,
            e.EndDate,
            e.StartTime,
            e.EndTime,
            e.Color,
            e.Location,
            e.MeetingId,
            e.UserId,
            e.CreatedAt,
            e.UpdatedAt,   
            MeetingTitle = e.Meeting != null ? e.Meeting.Title : null
        })
        .FirstOrDefaultAsync();

    return @event is null
        ? Results.NotFound(new { message = "Event not found." })
        : Results.Ok(@event);
});

        // POST: /api/events
        group.MapPost("/", async (Event @event, ApplicationDbContext context) =>
        {
            // Validate bắt buộc
            if (string.IsNullOrWhiteSpace(@event.Title))
                return Results.BadRequest("Title is required.");
            if (@event.UserId == Guid.Empty)
                return Results.BadRequest("UserId is required.");

            // Kiểm tra User tồn tại
            if (!await context.Users.AnyAsync(u => u.Id == @event.UserId))
                return Results.BadRequest("User does not exist.");

            // Kiểm tra Meeting (nếu có)
            if (@event.MeetingId.HasValue)
            {
                if (!await context.Meetings.AnyAsync(m => m.Id == @event.MeetingId.Value))
                    return Results.BadRequest("Referenced Meeting does not exist.");
            }

            // Validate ngày
            if (@event.StartDate.HasValue && @event.EndDate.HasValue)
            {
                if (@event.EndDate < @event.StartDate)
                    return Results.BadRequest("EndDate cannot be earlier than StartDate.");
            }

            // Validate thời gian (nếu có StartTime và EndTime)
            if (@event.StartTime.HasValue && @event.EndTime.HasValue)
            {
                if (@event.EndTime <= @event.StartTime)
                    return Results.BadRequest("EndTime must be after StartTime.");
            }

            // Thiết lập mặc định
            @event.Id = Guid.NewGuid();
            @event.CreatedAt = DateTime.UtcNow;
            @event.UpdatedAt = null;

            context.Events.Add(@event);
            await context.SaveChangesAsync();

            return Results.Created($"/api/events/{@event.Id}", @event);
        });

        // PUT: /api/events/{id}
        group.MapPut("/{id:guid}", async (Guid id, Event updatedEvent, ApplicationDbContext context) =>
        {
            if (id != updatedEvent.Id)
                return Results.BadRequest("Event ID in URL does not match ID in body.");

            var existingEvent = await context.Events.FindAsync(id);
            if (existingEvent is null)
                return Results.NotFound("Event not found.");

            // Validate bắt buộc
            if (string.IsNullOrWhiteSpace(updatedEvent.Title))
                return Results.BadRequest("Title is required.");
            if (updatedEvent.UserId == Guid.Empty)
                return Results.BadRequest("UserId is required.");

            // Kiểm tra User tồn tại
            if (!await context.Users.AnyAsync(u => u.Id == updatedEvent.UserId))
                return Results.BadRequest("User does not exist.");

            // Kiểm tra Meeting (nếu có)
            if (updatedEvent.MeetingId.HasValue)
            {
                if (!await context.Meetings.AnyAsync(m => m.Id == updatedEvent.MeetingId.Value))
                    return Results.BadRequest("Referenced Meeting does not exist.");
            }

            // Validate ngày
            if (updatedEvent.StartDate.HasValue && updatedEvent.EndDate.HasValue)
            {
                if (updatedEvent.EndDate < updatedEvent.StartDate)
                    return Results.BadRequest("EndDate cannot be earlier than StartDate.");
            }

            // Validate thời gian
            if (updatedEvent.StartTime.HasValue && updatedEvent.EndTime.HasValue)
            {
                if (updatedEvent.EndTime <= updatedEvent.StartTime)
                    return Results.BadRequest("EndTime must be after StartTime.");
            }

            // Cập nhật tất cả trường
            existingEvent.Title = updatedEvent.Title;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.StartDate = updatedEvent.StartDate;
            existingEvent.EndDate = updatedEvent.EndDate;
            existingEvent.StartTime = updatedEvent.StartTime;
            existingEvent.EndTime = updatedEvent.EndTime;
            existingEvent.Color = updatedEvent.Color;
            existingEvent.Location = updatedEvent.Location;
            existingEvent.MeetingId = updatedEvent.MeetingId;
            existingEvent.UserId = updatedEvent.UserId;
            existingEvent.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        // DELETE: /api/events/{id}
        group.MapDelete("/{id:guid}", async (Guid id, ApplicationDbContext context) =>
        {
            var @event = await context.Events.FindAsync(id);
            if (@event is null)
                return Results.NotFound("Event not found.");

            context.Events.Remove(@event);
            await context.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}