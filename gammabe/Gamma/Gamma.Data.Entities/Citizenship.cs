using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une citoyenneté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Citizenship
    {
        /// <summary>
        /// Obtient ou définit l'Id de la citoyenneté.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du pays associé à la citoyenneté.
        /// </summary>
        public Guid CountryId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la citoyenneté.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à la citoyenneté.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à la citoyenneté.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la citoyenneté.
        /// </summary>
        public CitizenshipStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le pays associé à la citoyenneté.
        /// </summary>
        public Country Country { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la citoyenneté.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à la citoyenneté.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à la citoyenneté.
        /// </summary>
        public Citizen Citizen { get; set; }
    }
}
