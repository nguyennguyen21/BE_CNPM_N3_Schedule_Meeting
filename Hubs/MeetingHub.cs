// Hubs/MeetingHub.cs
using Microsoft.AspNetCore.SignalR;

namespace BE_Schedule.Hubs;

public class MeetingHub : Hub
{
    public async Task JoinMeeting(string meetingId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, meetingId);
    }

    public async Task SendChat(string meetingId, string user, string message)
    {
        await Clients.Group(meetingId).SendAsync("ReceiveChat", user, message);
    }

    public async Task SendOffer(string meetingId, string offer, string from)
    {
        await Clients.Group(meetingId).SendAsync("ReceiveOffer", offer, from);
    }

    public async Task SendAnswer(string meetingId, string answer, string to)
    {
        await Clients.Client(to).SendAsync("ReceiveAnswer", answer);
    }

    public async Task SendIceCandidate(string meetingId, string candidate, string to)
    {
        await Clients.Client(to).SendAsync("ReceiveIceCandidate", candidate);
    }
}