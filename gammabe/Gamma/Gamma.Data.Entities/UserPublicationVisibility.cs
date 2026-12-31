using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente l'attribution de visibilité sur les publications dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class UserPublicationVisibility
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'attribution.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la publication associée à l'attribution.
        /// </summary>
        public Guid UserPublicationId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'attribution.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la publication associé à l'attribution.
        /// </summary>
        public UserPublication UserPublication { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à l'attribution.
        /// </summary>
        public User User { get; set; }
    }
}
