using System.Runtime.CompilerServices;

namespace TestTask.Server.DependencyInjection
{
    public static class Extensions
    {
        public static IServiceCollection AddBackgroundServices(this IServiceCollection services)
        {
            services.AddHostedService<SensorGeneratorService>();
            services.AddHostedService<BroadcastService>();

            return services;
        }

        public static IServiceCollection AddDataServices(this IServiceCollection services)
        {
            services.AddSingleton(new TelemetryStore(capacity: 100_000));
            services.AddSingleton<SensorPipeline>();

            return services;
        }
    }
}
