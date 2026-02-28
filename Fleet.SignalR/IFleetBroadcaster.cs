using Fleet.Domain;

namespace Fleet.SignalR;

public interface IFleetBroadcaster
{
    Task BroadcastAsync(GpsRecord record);
}