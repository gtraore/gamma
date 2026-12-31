using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une réaction sur une publication de groupe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityPublicationReaction
    {
        /// <summary>
        /// Obtient ou définit l'Id de la réaction.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la réaction.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la publication associée à la réaction.
        /// </summary>
        public Guid CommunityPublicationId { get; set; }

        /// <summary>
        /// Obtient ou définit le type de la réaction.
        /// </summary>
        public ReactionType Type { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la réaction.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la publication associée à la réaction.
        /// </summary>
        public CommunityPublication CommunityPublication { get; set; }
    }
}
