namespace Gamma.Business.Models.Requests
{
    /// <summary>
    /// Représente les informations de connexion dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class LoginRequest
    {
        /// <summary>
        /// Obtient ou définit l'identifiant de connexion.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Obtient ou définit le mot de passe de connexion.
        /// </summary>
        public string Password { get; set; }
    }
}
