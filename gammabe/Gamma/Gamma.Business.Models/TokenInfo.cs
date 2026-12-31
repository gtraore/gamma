using System;

namespace Gamma.Business.Models
{
    /// <summary>
    /// Représente les informations de validation dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class TokenInfo
    {
        /// <summary>
        /// Obtient ou définit l'identifiant à valider.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Obtient ou définit le token à valider.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Obtient ou définit la date d'expiration du token.
        /// </summary>
        public string ExpirationTime { get; set; }
    }
}
