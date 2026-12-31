using System;

namespace Gamma.Business.Models.Requests
{
    public class UpdateIdentifierRequest
    {
        /// <summary>
        /// Obtient ou définit l'id de l'utilisateur.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le nouveau email.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Obtient ou définit le nouveau téléphone.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Obtient ou définit le mot de passe de l'utilisateur.
        /// </summary>
        public string Password { get; set; }
    }
}
