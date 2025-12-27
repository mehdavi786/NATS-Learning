using Microsoft.AspNetCore.SignalR;

namespace WebSocketGateway.Hubs;

public class EventHub : Hub
{
    public async Task SendEvent(string eventType, string eventData)
    {
        await Clients.All.SendAsync("ReceiveEvent", eventType, eventData);
    }

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }
}