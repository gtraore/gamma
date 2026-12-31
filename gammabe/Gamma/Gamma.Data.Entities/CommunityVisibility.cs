using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente l'attribution de visibilité sur les communautés dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityVisibility
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'attribution.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la communauté associée à l'attribution.
        /// </summary>
        public Guid CommunityId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'attribution.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la communauté associé à l'attribution.
        /// </summary>
        public Community Community { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à l'attribution.
        /// </summary>
        public User User { get; set; }
    }
}
