namespace Gamma.Fondation.Logging
{
    /// <summary>
    /// Provides a mechanism to expose static instance of <see cref="ILog" /> object and make it available everywhere.
    /// </summary>
    public static class LogProvider
    {
        private static ILog _currentDefaultLogger;

        /// <summary>
        /// Obtient the current default Logger.
        /// </summary>
        /// <returns>The default logger implementing <see cref="ILog" />.</returns>
        public static ILog CurrentDefaultLogger
        {
            get { return _currentDefaultLogger; }
        }

        /// <summary>
        /// Sets the current default Logger to make it available everywhere.
        /// </summary>
        /// <param name="defaultLogger">The default logger.</param>
        public static void SetCurrentDefaultLogger(ILog defaultLogger)
        {
            _currentDefaultLogger = defaultLogger;
        }
    }
}
