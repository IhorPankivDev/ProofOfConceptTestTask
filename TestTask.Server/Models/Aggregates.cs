namespace TestTask.Server.Models
{
    public record Aggregates
    (
        DateTime WindowStartUtc,
        DateTime WindowEndUtc,
        int Count,
        double Min,
        double Max,
        double Mean,
        double StdDev
    );
}
