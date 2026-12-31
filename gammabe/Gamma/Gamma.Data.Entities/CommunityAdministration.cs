using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une administration de communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityAdministration
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'administration.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la communauté associée à l'administration.
        /// </summary>
        public Guid CommunityId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'administration.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la communauté associée à l'administration.
        /// </summary>
        public Community Community { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à l'administration.
        /// </summary>
        public User User { get; set; }
    }
}
