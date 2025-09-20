namespace TestTask.Server.Services
{
    public sealed class SensorGeneratorService : BackgroundService
    {
        private readonly SensorPipeline _pipeline;
        private readonly Random _rnd = new();
        private readonly string[] _sensors;

        public SensorGeneratorService(SensorPipeline pipeline)
        {
            _pipeline = pipeline;

            _sensors = Enumerable
                .Range(1, 10)
                .Select(i => $"sensor-{i}")
                .ToArray();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                var value = GenerateValue();

                for (int i = 0; i < 10; i++)
                {
                    var id = _sensors[_rnd.Next(_sensors.Length)];
                    _pipeline.TryWrite(new SensorReading(id, now, value));
                }
                await Task.Delay(1, stoppingToken);
            }
        }

        private double GenerateValue() => _rnd.Next(1, 100) + _rnd.NextDouble() * 5;        
    }
}
