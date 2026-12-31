using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une réponse à un commentaire sur une publication d'utilisateur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class UserPublicationResponse
    {
        /// <summary>
        /// Obtient ou définit l'Id de la réponse.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la réponse.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du commentaire associé à la réponse.
        /// </summary>
        public Guid UserPublicationCommentId { get; set; }

        /// <summary>
        /// Obtient ou définit le contenu de la réponse.
        /// </summary>
        public string Content { get; set; }
		
        /// <summary>
        /// Obtient ou définit le statut de la réponse.
        /// </summary>
        public ResponseStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la réponse.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit le commentaire associé à la réponse.
        /// </summary>
        public UserPublicationComment UserPublicationComment { get; set; }
    }
}
