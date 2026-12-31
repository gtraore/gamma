using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une réponse à un commentaire sur une révision dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class RevisionResponse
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
        /// Obtient ou définit l'Id de la personne associée à la réponse.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à la réponse.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du commentaire associé à la réponse.
        /// </summary>
        public Guid RevisionCommentId { get; set; }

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
        /// Obtient ou définit la personne associée à la réponse.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à la réponse.
        /// </summary>
        public Citizen Citizen { get; set; }

        /// <summary>
        /// Obtient ou définit le commentaire associé à la réponse.
        /// </summary>
        public RevisionComment RevisionComment { get; set; }
    }
}
