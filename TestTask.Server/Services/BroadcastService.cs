using Microsoft.AspNetCore.SignalR;
using TestTask.Server.Hubs;

namespace TestTask.Server.Services
{
    public sealed class BroadcastService : BackgroundService
    {
        private readonly SensorPipeline _pipeline;
        private readonly IHubContext<SensorHub> _hub;

        public BroadcastService(SensorPipeline pipeline, IHubContext<SensorHub> hub)
        {
            _pipeline = pipeline;
            _hub = hub;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var batch = new List<SensorReading>(500);
            var lastFlush = DateTime.UtcNow;

            await foreach (var reading in _pipeline.ReadAllAsync(stoppingToken))
            {
                batch.Add(reading);

                var now = DateTime.UtcNow;
                if (batch.Count >= 200 || (now - lastFlush) > TimeSpan.FromMilliseconds(100))
                {
                    var anomalies = AnomalyDetector.ZScore(batch).ToArray();
                    var aggregates = AnomalyDetector.ComputeAggregates(batch);

                    await _hub.Clients.All.SendAsync("sensorBatch", new
                    {
                        readings = batch,
                        aggregates,
                        anomalies
                    }, stoppingToken);

                    batch.Clear();

                    lastFlush = now;
                }
            }
        }
    }
}
