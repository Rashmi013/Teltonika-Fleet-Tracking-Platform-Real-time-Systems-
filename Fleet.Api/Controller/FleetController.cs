using Fleet.Domain;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;
using System.Text;
using StackExchange.Redis;
using System.Text.Json;
using System.Net;

namespace Fleet.Api.Controllers;

[ApiController]
[Route("api/fleet")]
public class FleetController : ControllerBase
{
    private readonly IDatabase _redis;

    public FleetController(IConnectionMultiplexer mux)
    {
        _redis = mux.GetDatabase();
    }
    // 1️⃣ Health
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "Fleet API running",
            time = DateTime.UtcNow
        });
    }

    //[HttpGet("live")]
    //public async Task<IActionResult> Live(string imei)
    //{
    //    var val = await _redis.StringGetAsync($"truck:{imei}:last");

    //    if (val.IsNullOrEmpty) return NotFound();

    //    var record = JsonSerializer.Deserialize<GpsRecord>(val!.ToString());
    //    return Ok(record);
    //}

    // 3️⃣ Fleet live (dummy)
    //[HttpGet("live-all")]
    //public IActionResult LiveAll()
    //{
    //    var list = new List<GpsRecord>
    //    {
    //        new("111", DateTime.UtcNow, 28.6, 77.2, 30, 90, 100, 7),
    //        new("222", DateTime.UtcNow, 19.0, 72.8, 50, 180, 50, 10)
    //    };

    //    return Ok(list);
    //}

    // 4️⃣ 
    //[HttpGet("history")]
    //public IActionResult History(string imei, DateTime from, DateTime to)
    //{
    //    var data = new List<GpsRecord>
    //    {
    //        new(imei, from.AddMinutes(5), 28.1, 77.1, 30, 0, 0, 6),
    //        new(imei, from.AddMinutes(10), 28.2, 77.2, 35, 10, 0, 7),
    //    };

    //    return Ok(data);
    //}

  
    [HttpGet("simulate")]
    public async Task<IActionResult> Simulate()
    {
        using var client = new TcpClient("localhost", 5027);
        var stream = client.GetStream();

        var imei = "123456789012345";
        var imeiBytes = Encoding.ASCII.GetBytes(imei);

        var len = BitConverter.GetBytes(
            IPAddress.HostToNetworkOrder((short)imeiBytes.Length));

        await stream.WriteAsync(len);
        await stream.WriteAsync(imeiBytes);

        await stream.ReadAsync(new byte[1]);

        // ---------------- VALID CODEC8 PACKET ----------------
        var packet = new byte[]
        {
            0,0,0,0,
            0,0,0,33,
            0x08,
            0x01,

            0,0,1,139,120,0,0,0, // timestamp

            0x01, // priority

            0,0,0,1, // lon
            0,0,0,1, // lat

            0,1, // altitude
            0,1, // angle
            5,   // satellites
            0,20,// speed

            0, // event io
            0, // total io
            0,0,0,0,

            0x01,
            0,0,0,0
        };

        await stream.WriteAsync(packet);

        return Ok("Simulated Teltonika packet sent");
    }
}