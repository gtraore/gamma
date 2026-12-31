using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une relation entre personnes dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Circle
    {
        /// <summary>
        /// Obtient ou définit l'Id du cercle.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur ayant demandé la relation.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne ayant demandé la relation.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur ayant confirmé la relation.
        /// </summary>
        public Guid LinkedUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne ayant confirmé la relation.
        /// </summary>
        public Guid LinkedPersonId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la relation.
        /// </summary>
        public CircleStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur ayant demandé la relation.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne ayant demandé la relation.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur ayant confirmé la relation.
        /// </summary>
        public User LinkedUser { get; set; }

        /// <summary>
        /// Obtient ou définit la personne ayant confirmé la relation.
        /// </summary>
        public Person LinkedPerson { get; set; }
    }
}
