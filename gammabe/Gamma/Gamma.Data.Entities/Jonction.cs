using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une jonction à une communauté dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Jonction
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'appartenance.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la communauté associée à la jonction.
        /// </summary>
        public Guid CommunityId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la jonction.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la jonction.
        /// </summary>
        public JonctionStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la communauté associé à la jonction.
        /// </summary>
        public Community Community { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la jonction.
        /// </summary>
        public User User { get; set; }
    }
}
