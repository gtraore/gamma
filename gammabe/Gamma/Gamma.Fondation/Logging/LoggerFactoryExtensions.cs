namespace Gamma.Fondation.Logging
{
    using System.ComponentModel;
    using global::Serilog;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Extends <see cref="ILoggerFactory"/> with Serilog configuration methods.
    /// </summary>
    public static class LoggerFactoryExtensions
    {
        /// <summary>
        /// Add Serilog to the logging pipeline.
        /// </summary>
        /// <param name="factory">The logger factory to configure.</param>
        /// <returns>The logger factory.</returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ILoggerFactory AddSerilogLogging(
            this ILoggerFactory factory)
        {
            return factory.AddSerilog(Log.Logger);
        }

        /// <summary>
        /// Add Serilog to the logging pipeline.
        /// </summary>
        /// <param name="factory">The logger factory to configure.</param>
        /// <param name="dispose">When true, dispose <see cref="Serilog.ILogger"/> when the framework disposes the provider. If the
        /// logger is not specified but <paramref name="dispose"/> is true, the <see cref="Log.CloseAndFlush()"/> method will be
        /// called on the static <see cref="Log"/> class instead.</param>
        /// <returns>The logger factory.</returns>
        public static ILoggerFactory AddLogging(
            this ILoggerFactory factory,
            bool dispose = false)
        {
            return factory.AddSerilog(Log.Logger, dispose);
        }
    }
}
