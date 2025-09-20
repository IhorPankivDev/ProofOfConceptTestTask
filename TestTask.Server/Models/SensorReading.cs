namespace TestTask.Server.Models
{
    public record SensorReading
    (
        string SensorId,
        DateTime TimestampUtc,
        double Value
    );
}
