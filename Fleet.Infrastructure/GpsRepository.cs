using Fleet.Domain;
using Npgsql;

namespace Fleet.Infrastructure;

public class GpsRepository : IGpsRepository
{
    private readonly string _cs;

    public GpsRepository(string connectionString)
    {
        _cs = connectionString;
    }

    public async Task InsertAsync(GpsRecord r)
    {
        await using var conn = new NpgsqlConnection(_cs);
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
        INSERT INTO gps_logs
        (time, imei, latitude, longitude, speed, heading, altitude, satellites, geom)
        VALUES (@t,@i,@lat,@lng,@s,@h,@a,@sat,
        ST_SetSRID(ST_Point(@lng,@lat),4326))", conn);

        cmd.Parameters.AddWithValue("t", r.Timestamp);
        cmd.Parameters.AddWithValue("i", r.Imei);
        cmd.Parameters.AddWithValue("lat", r.Lat);
        cmd.Parameters.AddWithValue("lng", r.Lng);
        cmd.Parameters.AddWithValue("s", r.Speed);
        cmd.Parameters.AddWithValue("h", r.Heading);
        cmd.Parameters.AddWithValue("a", r.Altitude);
        cmd.Parameters.AddWithValue("sat", r.Satellites);

        await cmd.ExecuteNonQueryAsync();
    }
}