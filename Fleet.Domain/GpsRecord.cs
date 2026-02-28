namespace Fleet.Domain;

public record GpsRecord(
    string Imei,
    DateTime Timestamp,
    double Lat,
    double Lng,
    int Speed,
    int Heading,
    int Altitude,
    int Satellites);