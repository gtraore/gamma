using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une conversation avec une communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityConversation
    {
        /// <summary>
        /// Obtient ou définit l'Id de la conversation.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la comunauté associée à la conversation.
        /// </summary>
        public Guid CommunityId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la conversation.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la conversation.
        /// </summary>
        public CommunityConversationStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la communauté associée à la conversation.
        /// </summary>
        public Community Community { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la conversation.
        /// </summary>
        public User User { get; set; }
    }
}
