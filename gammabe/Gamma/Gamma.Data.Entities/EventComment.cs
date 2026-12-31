using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un commentaire sur un événement dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class EventComment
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
        /// Obtient ou définit l'Id de la personne associée au commentaire.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé au commentaire.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'événement associé au commentaire.
        /// </summary>
        public Guid EventId { get; set; }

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
        /// Obtient ou définit la personne associée au commentaire.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé au commentaire.
        /// </summary>
        public Citizen Citizen { get; set; }

        /// <summary>
        /// Obtient ou définit l'événement associé au commentaire.
        /// </summary>
        public Event Event { get; set; }
    }
}
