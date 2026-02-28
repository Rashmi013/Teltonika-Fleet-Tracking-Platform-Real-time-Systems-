namespace Fleet.Domain;

public class AvlRecord
{
    public DateTime Timestamp { get; set; }
    public byte Priority { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public short Altitude { get; set; }
    public short Angle { get; set; }
    public byte Satellites { get; set; }
    public short Speed { get; set; }
    public Dictionary<int, long> IoElements { get; set; } = new();
}