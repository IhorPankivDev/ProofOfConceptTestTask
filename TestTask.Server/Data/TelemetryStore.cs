namespace TestTask.Server.Data
{
    public class TelemetryStore
    {
        private readonly CircularBuffer<SensorReading> _buffer;
        private readonly TimeSpan _retention = TimeSpan.FromHours(24);
        private readonly object _lock = new();

        public TelemetryStore(int capacity = 100_000) => _buffer = new(capacity);

        public void Add(SensorReading reading) => _buffer.Add(reading);

        public IReadOnlyList<SensorReading> GetRecentSnapshot()
            => _buffer.Snapshot().ToList();

        public IReadOnlyList<SensorReading> GetSince(DateTime cutoffUtc)
            => _buffer.Snapshot().Where(r => r.TimestampUtc >= cutoffUtc).ToList();
    }
}
