using Fleet.Domain;
using Microsoft.AspNetCore.SignalR;

namespace Fleet.SignalR;

public class FleetBroadcaster : IFleetBroadcaster
{
    private readonly IHubContext<FleetHub> _hub;

    public FleetBroadcaster(IHubContext<FleetHub> hub)
    {
        _hub = hub;
    }

    public async Task BroadcastAsync(GpsRecord record)
    {
        // send to all clients
        await _hub.Clients.All.SendAsync("truck_update", record);
    }
}