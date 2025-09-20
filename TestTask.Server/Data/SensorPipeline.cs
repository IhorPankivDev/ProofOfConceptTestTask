using System.Threading.Channels;

namespace TestTask.Server.Data
{
    public sealed class SensorPipeline
    {
        private readonly Channel<SensorReading> _channel;
        const int MAX_CAPACITY = 100_000;
        public SensorPipeline()
        {
            _channel = Channel.CreateBounded<SensorReading>(new BoundedChannelOptions(MAX_CAPACITY)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.DropOldest
            });
        }

        public bool TryWrite(SensorReading reading)
        {
            return _channel.Writer.TryWrite(reading);
        }

        public ValueTask WriteAsync(SensorReading reading, CancellationToken ct = default)
        {
            return _channel.Writer.WriteAsync(reading, ct);
        }

        public IAsyncEnumerable<SensorReading> ReadAllAsync(CancellationToken ct = default)
        {
            return _channel.Reader.ReadAllAsync(ct);
        }
    }
}
