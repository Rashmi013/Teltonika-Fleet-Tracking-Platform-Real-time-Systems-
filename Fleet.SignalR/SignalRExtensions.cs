using Microsoft.Extensions.DependencyInjection;

namespace Fleet.SignalR;

public static class SignalRExtensions
{
    public static IServiceCollection AddFleetSignalR(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddSingleton<IFleetBroadcaster, FleetBroadcaster>();
        return services;
    }
}