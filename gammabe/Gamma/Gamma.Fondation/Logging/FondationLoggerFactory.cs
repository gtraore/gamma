namespace Gamma.Fondation.Logging
{
    using global::Serilog;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Classe factory pour configurer le logging serilog.
    /// </summary>
    public static class FondationLoggerFactory
    {
        /// <summary>
        /// Setup le logger avec la config fournie.
        /// </summary>
        /// <param name="configuration">Host application's configuration.</param>
        /// <returns>Le logger.</returns>
        public static ILog SetupLogger(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration()
                            .Enrich.WithThreadId()
                            .Enrich.WithProperty("MachineName", System.Environment.MachineName)
                            .Enrich.FromLogContext()
                            .ReadFrom.Configuration(configuration)
                            .CreateLogger();
            ILog mainLogger = new MainLogger(configuration);
            LogProvider.SetCurrentDefaultLogger(mainLogger);
            return mainLogger;
        }

        /// <summary>
        /// Setup le logger avec la config par défaut.
        /// </summary>
        /// <returns>Le logger.</returns>
        public static ILog SetupLogger()
        {
            Log.Logger = new LoggerConfiguration()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("MachineName", System.Environment.MachineName)
                .Enrich.FromLogContext()
                .MinimumLevel.Verbose()
                .WriteTo.File(@"C:\Logs\defaultlog.log", Serilog.Events.LogEventLevel.Debug, "{MachineName} {ThreadId} {Timestamp:HH:mm:ss:ms} [{Level:u3}] {Message}{NewLine}{Exception}")
                .CreateLogger();
            return new MainLogger();
        }
    }
}
