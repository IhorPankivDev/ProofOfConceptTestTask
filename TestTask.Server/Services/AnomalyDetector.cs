namespace TestTask.Server.Services
{
    public static class AnomalyDetector
    {
        public static IEnumerable<SensorReading> ZScore(IEnumerable<SensorReading> batch, double threshold = 3.5)
        {
            var values = batch.Select(b => b.Value).ToArray();
            if (values.Length < 10) yield break;

            var mean = values.Average();
            var variance = values.Select(v => (v - mean) * (v - mean)).Average();
            var std = Math.Sqrt(variance);

            if (std == 0) yield break;

            foreach (var r in batch)
            {
                var z = Math.Abs((r.Value - mean) / std);
                if (z >= threshold) yield return r;
            }
        }

        public static Aggregates ComputeAggregates(IEnumerable<SensorReading> window)
        {
            var arr = window as SensorReading[] ?? window.ToArray();
            if (arr.Length == 0)
                return new(DateTime.MinValue, DateTime.MinValue, 0, 0, 0, 0, 0);

            var min = arr.Min(r => r.Value);
            var max = arr.Max(r => r.Value);
            var mean = arr.Average(r => r.Value);
            var std = Math.Sqrt(arr.Select(r => (r.Value - mean) * (r.Value - mean)).Average());

            var start = arr.Min(r => r.TimestampUtc);
            var end = arr.Max(r => r.TimestampUtc);
            return new(start, end, arr.Length, min, max, mean, std);
        }
    }
}
