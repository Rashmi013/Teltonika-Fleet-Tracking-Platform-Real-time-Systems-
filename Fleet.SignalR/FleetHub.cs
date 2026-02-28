using Microsoft.AspNetCore.SignalR;

namespace Fleet.SignalR;

public class FleetHub : Hub
{
    public async Task SubscribeFleet(string fleetId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, fleetId);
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