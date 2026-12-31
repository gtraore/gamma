using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une appartenance à un groupe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Membership
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'appartenance.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du groupe associé à l'appartenance.
        /// </summary>
        public Guid GroupId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'appartenance.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de l'appartenance.
        /// </summary>
        public MembershipStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le groupe associé à l'appartenance.
        /// </summary>
        public Group Group { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à l'appartenance.
        /// </summary>
        public User User { get; set; }
    }
}
