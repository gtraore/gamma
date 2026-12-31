namespace Gamma.Business.Models
{
    /// <summary>
    /// Représente les informations de stockage de mots de passe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class PasswordHashSalt
    {
        /// <summary>
        /// Obtient ou définit le Hash du mot de passe.
        /// </summary>
        public string Hash { get; set; }

        /// <summary>
        /// Obtient ou définit le Salt du mot de passe.
        /// </summary>
        public string Salt { get; set; }
    }
}
