using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une participation dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Participation
    {
        /// <summary>
        /// Obtient ou définit l'Id de la participation.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'événement associé à la participation.
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la participation.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à la participation.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à la participation.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la participation.
        /// </summary>
        public ParticipationStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'événement associé à la participation.
        /// </summary>
        public Event Event { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la participation.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à la participation.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à la participation.
        /// </summary>
        public Citizen Citizen { get; set; }
    }
}
