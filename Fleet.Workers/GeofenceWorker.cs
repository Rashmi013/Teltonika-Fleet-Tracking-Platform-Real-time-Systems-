using Dapper;
using Fleet.Domain;
using Npgsql;
using StackExchange.Redis;
using System.Text.Json;

public class GeofenceWorker : BackgroundService
{
    private readonly string _cs = "YOUR_CONN_STRING";
    private readonly IDatabase _redis;

    public GeofenceWorker()
    {
        var mux = ConnectionMultiplexer.Connect("localhost:6379");
        _redis = mux.GetDatabase();
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var val = await _redis.ListLeftPopAsync("gps-queue");

            if (val.IsNullOrEmpty)
            {
                await Task.Delay(200);
                continue;
            }

            var gps = JsonSerializer.Deserialize<GpsRecord>((string)val!);

            await using var conn = new NpgsqlConnection(_cs);

            var geofence = await conn.QueryFirstOrDefaultAsync<string>(@"
                SELECT name
                FROM geofences
                WHERE ST_Contains(
                    area,
                    ST_SetSRID(ST_Point(@lng,@lat),4326)
                )",
                new { lng = gps!.Lng, lat = gps.Lat });

            if (geofence != null)
            {
                Console.WriteLine($" {gps.Imei} entered {geofence}");
            }
        }
    }
}