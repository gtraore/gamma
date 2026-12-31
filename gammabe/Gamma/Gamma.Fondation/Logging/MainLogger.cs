namespace Gamma.Fondation.Logging
{
    using System;
    using Microsoft.Extensions.Configuration;
    using Serilog;

    /// <summary>
    /// Le logging API core, utilisé pour écrire les évenements de log.
    /// </summary>
    /// <Remarks>
    /// Les méthodes sont garanties de ne jamais lancer d'exceptions.
    /// </Remarks>
    public class MainLogger : ILog
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MainLogger"/>.
        /// </summary>
        public MainLogger()
        {
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MainLogger"/>.
        /// </summary>
        /// <param name="configuration"><see cref="IConfiguration"/>Les configurations du système.</param>
        public MainLogger(IConfiguration configuration)
        {
        }

        /// <inheritdoc/>
        public void Debug(string messageTemplate)
        {
            try
            {
                Log.Logger.Debug(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Debug(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Debug(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Error(string messageTemplate)
        {
            try
            {
                Log.Logger.Error(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Error(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Error(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Fatal(string messageTemplate)
        {
            try
            {
                Log.Logger.Fatal(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Fatal(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Fatal(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Information(string messageTemplate)
        {
            try
            {
                Log.Logger.Information(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Information(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Information(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Verbose(string messageTemplate)
        {
            try
            {
                Log.Logger.Verbose(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Verbose(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Verbose(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Warning(string messageTemplate)
        {
            try
            {
                Log.Logger.Warning(messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Warning(Exception exception, string messageTemplate)
        {
            try
            {
                Log.Logger.Warning(exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel level, string messageTemplate)
        {
            try
            {
                Serilog.Events.LogEventLevel logEventLevel = (Serilog.Events.LogEventLevel)Enum.Parse(typeof(Serilog.Events.LogEventLevel), level.ToString());
                Log.Logger.Write(logEventLevel, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel level, Exception exception, string messageTemplate)
        {
            try
            {
                Serilog.Events.LogEventLevel logEventLevel = (Serilog.Events.LogEventLevel)Enum.Parse(typeof(Serilog.Events.LogEventLevel), level.ToString());
                Log.Logger.Write(logEventLevel, exception, messageTemplate);
            }
            catch
            {
            }
        }

        /// <inheritdoc/>
        public bool IsEnabled(LogEventLevel level)
        {
            try
            {
                Serilog.Events.LogEventLevel logEventLevel = (Serilog.Events.LogEventLevel)Enum.Parse(typeof(Serilog.Events.LogEventLevel), level.ToString());
                return Log.Logger.IsEnabled(logEventLevel);
            }
            catch
            {
                return false;
            }
        }
    }
}
