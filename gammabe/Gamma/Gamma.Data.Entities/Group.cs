using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un groupe dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Group
    {
        /// <summary>
        /// Obtient ou définit l'Id du groupe.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur qui a créé le groupe.
        /// </summary>
        public Guid InitiatingUserId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du groupe.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du groupe.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du groupe.
        /// </summary>
        public GroupStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur qui a créé à le groupe.
        /// </summary>
        public User InitiatingUser { get; set; }
    }
}
