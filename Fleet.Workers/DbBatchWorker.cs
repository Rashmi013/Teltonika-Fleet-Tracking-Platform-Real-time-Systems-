using Fleet.Domain;
using Npgsql;
using StackExchange.Redis;
using System.Text.Json;

namespace Fleet.Workers;

public class DbBatchWorker : BackgroundService
{
    private readonly string _cs =
        "Host=localhost;Port=5433;Username=postgres;Password=emeis@123;Database=timescaledb";

    private readonly IDatabase _redis;

    public DbBatchWorker()
    {
        var mux = ConnectionMultiplexer.Connect("localhost:6379");
        _redis = mux.GetDatabase();
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        Console.WriteLine("🚀 DB Worker started...");

        var batch = new List<GpsRecord>(200);

        while (!ct.IsCancellationRequested)
        {
            var value = await _redis.ListLeftPopAsync("gps-queue");

            if (value.IsNullOrEmpty)
            {
                // flush partial batch
                if (batch.Count > 0)
                {
                    await InsertBatch(batch);
                    batch.Clear();
                }

                await Task.Delay(100);
                continue;
            }

            var record = JsonSerializer.Deserialize<GpsRecord>((string)value!)!;

            batch.Add(record);

            // Redis latest cache
            var json = JsonSerializer.Serialize(record);

            await _redis.StringSetAsync(
                $"truck:{record.Imei}:last",
                json,
                TimeSpan.FromHours(24));

            Console.WriteLine($"WORKER GOT: {record.Lat},{record.Lng}");

            if (batch.Count >= 200)
            {
                await InsertBatch(batch);
                batch.Clear();
            }
        }
    }

    private async Task InsertBatch(List<GpsRecord> records)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();

        using var writer = conn.BeginBinaryImport(@"
        COPY gps_logs 
        (time, imei, latitude, longitude, speed, heading, altitude, satellites) 
        FROM STDIN (FORMAT BINARY)");

        foreach (var r in records)
        {
            writer.StartRow();
            writer.Write(r.Timestamp);
            writer.Write(r.Imei);
            writer.Write(r.Lat);
            writer.Write(r.Lng);
            writer.Write(r.Speed);
            writer.Write(r.Heading);
            writer.Write(r.Altitude);
            writer.Write(r.Satellites);
            
        }

        writer.Complete();
        Console.WriteLine("Batch Inseted Successfully.");
    }
}