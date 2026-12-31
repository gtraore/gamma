using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une publication sur une communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityPublication
    {
        /// <summary>
        /// Obtient ou définit l'Id de la publication.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la publication.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la communauté associée à la publication.
        /// </summary>
        public Guid CommunityId { get; set; }
		
        /// <summary>
        /// Obtient ou définit le contenu de la publication.
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la publication partagée.
        /// </summary>
        public Guid? SharedPublicationId { get; set; }

        /// <summary>
        /// Obtient ou définit la visibilité de la publication.
        /// </summary>
        public PublicationVisibility Visibility { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la publication.
        /// </summary>
        public PublicationStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la publication.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la communauté associée à la publication.
        /// </summary>
        public Community Community { get; set; }
    }
}
