using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Community
    {
        /// <summary>
        /// Obtient ou définit l'Id de la communauté.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur qui a créé la communauté.
        /// </summary>
        public Guid InitiatingUserId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la communauté.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description de la communauté.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit la visibilité de la communauté.
        /// </summary>
        public Enums.CommunityVisibility Visibility { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la communauté.
        /// </summary>
        public CommunityStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur qui a créé à la communauté.
        /// </summary>
        public User InitiatingUser { get; set; }
    }
}
