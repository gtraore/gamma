using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un commentaire sur une publication de groupe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityPublicationComment
    {
        /// <summary>
        /// Obtient ou définit l'Id du commentaire.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au commentaire.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la publication associée au commentaire.
        /// </summary>
        public Guid CommunityPublicationId { get; set; }

        /// <summary>
        /// Obtient ou définit le contenu du commentaire.
        /// </summary>
        public string Content { get; set; }
		
        /// <summary>
        /// Obtient ou définit le statut du commentaire.
        /// </summary>
        public CommentStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au commentaire.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la publication associée au commentaire.
        /// </summary>
        public CommunityPublication CommunityPublication { get; set; }
    }
}
