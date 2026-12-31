using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un événement dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Event
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'événement.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'événement.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à l'événement.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à l'événement.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'événement.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la date de début.
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Obtient ou définit la date de fin.
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Obtient ou définit la description de l'événement.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de l'événement.
        /// </summary>
        public EventStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à l'événement.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à l'événement.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à l'événement.
        /// </summary>
        public Citizen Citizen { get; set; }
    }
}
