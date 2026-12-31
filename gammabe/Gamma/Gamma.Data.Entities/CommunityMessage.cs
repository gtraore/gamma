using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un message avec une communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityMessage
    {
        /// <summary>
        /// Obtient ou définit l'Id du message.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la conversation associée au message.
        /// </summary>
        public Guid CommunityConversationId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur émétteur associé au message.
        /// </summary>
        public Guid SenderUserId { get; set; }

        /// <summary>
        /// Obtient ou définit le contenu du message.
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du message.
        /// </summary>
        public MessageStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la conversation associée au message.
        /// </summary>
        public CommunityConversation CommunityConversation { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au message.
        /// </summary>
        public User SenderUser { get; set; }
    }
}
