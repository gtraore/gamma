namespace Gamma.Business.Models.Requests
{
    /// <summary>
    /// Représente les informations de mise à jour du mot de passe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class UpdatePasswordRequest
    {
        /// <summary>
        /// Obtient ou définit l'identifiant
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Obtient ou définit le mot de passe de connexion.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Obtient ou définit le nouveau mot de passe de connexion.
        /// </summary>
        public string NewPassword { get; set; }
    }
}