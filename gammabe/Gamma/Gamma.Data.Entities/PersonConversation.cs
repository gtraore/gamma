using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une conversation entre personnes dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class PersonConversation
    {
        /// <summary>
        /// Obtient ou définit l'Id de la conversation.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur émétteur associé à la conversation.
        /// </summary>
        public Guid SenderUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne éméttrice associée à la conversation.
        /// </summary>
        public Guid SenderPersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la conversation.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à la conversation.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la conversation.
        /// </summary>
        public PersonConversationStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur émétteur associé à la conversation.
        /// </summary>
        public User SenderUser { get; set; }

        /// <summary>
        /// Obtient ou définit la personne éméttrice associée à la conversation.
        /// </summary>
        public Person SenderPerson { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la conversation.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à la conversation.
        /// </summary>
        public Person Person { get; set; }
    }
}
