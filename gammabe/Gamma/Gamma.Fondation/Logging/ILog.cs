namespace Gamma.Fondation.Logging
{
    using System;

    /// <summary>
    /// Répresente un logger.
    /// </summary>
    public interface ILog
    {
        /// <summary>
        /// Écrire une information de debugging dans le log. Niveau Serilog.Events.LogEventLevel.Debug et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Debug(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire une information de debugging dans le log. Niveau Serilog.Events.LogEventLevel.Debug.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Debug(string messageTemplate);

        /// <summary>
        /// Écrire une déscription d'erreur dans le log. Niveau Serilog.Events.LogEventLevel.Error et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Error(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire une déscription d'erreur dans le log. Niveau Serilog.Events.LogEventLevel.Error.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Error(string messageTemplate);

        /// <summary>
        /// Écrire une déscription d'erreur fatal dans le log. Niveau Serilog.Events.LogEventLevel.Fatal et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Fatal(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire une déscription d'erreur fatal dans le log. Niveau Serilog.Events.LogEventLevel.Fatal.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Fatal(string messageTemplate);

        /// <summary>
        /// Écrire une information dans le log. Niveau Serilog.Events.LogEventLevel.Information et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Information(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire une information dans le log. Niveau Serilog.Events.LogEventLevel.Information.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Information(string messageTemplate);

        /// <summary>
        /// Indique si un niveau d'évenement de log est active.
        /// </summary>
        /// <param name="level">Le niveau d'évenement de log.</param>
        /// <returns>Un indicateur du statut du log.</returns>
        bool IsEnabled(LogEventLevel level);

        /// <summary>
        /// Écrire avec détails dans le log. Niveau Serilog.Events.LogEventLevel.Verbose et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Verbose(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire avec détails dans le log. Niveau Serilog.Events.LogEventLevel.Verbose.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Verbose(string messageTemplate);

        /// <summary>
        /// Écrire un avertissement dans le log. Niveau Serilog.Events.LogEventLevel.Warning et exception associé.
        /// </summary>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Warning(Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire un avertissement dans le log. Niveau Serilog.Events.LogEventLevel.Warning.
        /// </summary>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Warning(string messageTemplate);

        /// <summary>
        /// Écrire dans le log avec le niveau spécifié et exception associé.
        /// </summary>
        /// <param name="level">Le niveau du évenement.</param>
        /// <param name="exception">L'exception liée à l'évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Write(LogEventLevel level, Exception exception, string messageTemplate);

        /// <summary>
        /// Écrire dans le log avec le niveau spécifié.
        /// </summary>
        /// <param name="level">Le niveau du évenement.</param>
        /// <param name="messageTemplate">Modèle de message qui décrit l'evenement.</param>
        void Write(LogEventLevel level, string messageTemplate);
    }
}