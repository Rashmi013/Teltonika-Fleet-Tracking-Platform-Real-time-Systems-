using Fleet.Domain;
using System.Net;

namespace Fleet.Processing;

public static class Codec8Parser
{
    public static List<GpsRecord> Parse(ReadOnlySpan<byte> data, string imei)
    {
        var list = new List<GpsRecord>();

        int index = 8; // skip preamble + length

        byte codec = data[index++];
        byte count = data[index++];

        for (int i = 0; i < count; i++)
        {
            long ts = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt64(data.Slice(index, 8)));
            index += 8;

            index++; // priority

            int lon = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt32(data.Slice(index, 4))); index += 4;

            int lat = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt32(data.Slice(index, 4))); index += 4;

            short alt = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt16(data.Slice(index, 2))); index += 2;

            short angle = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt16(data.Slice(index, 2))); index += 2;

            int sats = data[index++];

            short speed = IPAddress.NetworkToHostOrder(
                BitConverter.ToInt16(data.Slice(index, 2))); index += 2;

            var gps = new GpsRecord(
                imei,
                DateTimeOffset.FromUnixTimeMilliseconds(ts).UtcDateTime,
                lat / 10000000.0,
                lon / 10000000.0,
                speed,
                angle,
                alt,
                sats);

            list.Add(gps);

            index = SkipIoElements(data, index);
        }

        ValidateCRC(data);

        return list;
    }

    // Simplified IO skipping
    private static int SkipIoElements(ReadOnlySpan<byte> data, int index)
    {
        byte eventIo = data[index++];
        byte totalIo = data[index++];

        byte oneByte = data[index++];
        index += oneByte * 2;

        byte twoByte = data[index++];
        index += twoByte * 3;

        byte fourByte = data[index++];
        index += fourByte * 5;

        byte eightByte = data[index++];
        index += eightByte * 9;

        return index;
    }

    // CRC16 IBM
    private static void ValidateCRC(ReadOnlySpan<byte> data)
    {
        ushort received = (ushort)IPAddress.NetworkToHostOrder(
            BitConverter.ToInt16(data[^2..]));

        ushort calculated = Crc16.Compute(data.Slice(8, data.Length - 10));

        if (received != calculated)
            Console.WriteLine("⚠ CRC mismatch");
    }
}