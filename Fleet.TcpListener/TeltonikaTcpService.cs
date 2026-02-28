using Fleet.Domain;
using Fleet.Processing;
using StackExchange.Redis;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace Fleet.TcpListener;

public class TeltonikaTcpService : BackgroundService
{
    private readonly System.Net.Sockets.TcpListener _listener =
        new(IPAddress.Any, 5027);
    private readonly IDatabase _redis;

    public TeltonikaTcpService()
    {
        var mux = ConnectionMultiplexer.Connect("localhost:6379");
        _redis = mux.GetDatabase();
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _listener.Start();
        Console.WriteLine("🚀 TCP Listener started on 5027");

        while (!ct.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync(ct);
            _ = Task.Run(() => HandleClient(client, ct));
        }
    }

    private async Task HandleClient(TcpClient client, CancellationToken ct)
    {
        try
        {
            using var stream = client.GetStream();


            var lenBytes = new byte[2];
            await stream.ReadAsync(lenBytes, ct);
            int len = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(lenBytes));

            var imeiBytes = new byte[len];
            await stream.ReadAsync(imeiBytes, ct);
            string imei = Encoding.ASCII.GetString(imeiBytes);

            Console.WriteLine($"📡 IMEI CONNECTED: {imei}");

            await stream.WriteAsync(new byte[] { 1 }, ct);

            var buffer = new byte[8192];

            while (!ct.IsCancellationRequested)
            {
                int read = await stream.ReadAsync(buffer, ct);
                Console.WriteLine($"📦 RAW BYTES RECEIVED: {read}");
                if (read == 0) break;

                try
                {
                    var records = Codec8Parser.Parse(buffer[..read], imei);

                    Console.WriteLine($"📦 Parsed {records.Count} AVL records");

                    foreach (var r in records)
                    {
                        var json = JsonSerializer.Serialize(r);

                        // Push to Redis queue
                        await _redis.ListRightPushAsync("gps-queue", json);

                        Console.WriteLine($"📍 {r.Imei} → {r.Lat},{r.Lng}");
                    }

                    // Send ACK with record count
                    var ack = BitConverter.GetBytes(
                        IPAddress.HostToNetworkOrder(records.Count));

                    await stream.WriteAsync(ack, ct);
                }
                catch (Exception parseEx)
                {
                    Console.WriteLine("⚠ Parse error: " + parseEx.Message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ TCP ERROR: " + ex.Message);
        }
    }
}