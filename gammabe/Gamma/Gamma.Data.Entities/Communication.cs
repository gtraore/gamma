using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une communication dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Communication
    {
        /// <summary>
        /// Obtient ou définit l'Id du voyage.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du template associé à la Communication.
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'expéditeur associé à la Communication.
        /// </summary>
        public Guid SenderUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du destinataire associé à la Communication.
        /// </summary>
        public Guid ReceiverUserId { get; set; }

        /// <summary>
        /// Obtient ou définit le code du template associé à la Communication.
        /// </summary>
        public string TemplateCode { get; set; }

        /// <summary>
        /// Obtient ou définit la date de la distribution de la Communication.
        /// </summary>
        public DateTime DiffusionDate { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la Communication.
        /// </summary>
        public CommunicationStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le template associé à la Communication.
        /// </summary>
        public Template Template { get; set; }

        /// <summary>
        /// Obtient ou définit l'expéditeur associé à la Communication.
        /// </summary>
        public User SenderUser { get; set; }

        /// <summary>
        /// Obtient ou définit le destinataire associé à la Communication.
        /// </summary>
        public User ReceiverUser { get; set; }
    }
}
