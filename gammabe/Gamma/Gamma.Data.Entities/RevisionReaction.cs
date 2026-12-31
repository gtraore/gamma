using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une réaction sur une révision dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class RevisionReaction
    {
        /// <summary>
        /// Obtient ou définit l'Id de la réaction.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la réaction.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à la réaction.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à la réaction.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la révision associée à la réaction.
        /// </summary>
        public Guid RevisionId { get; set; }

        /// <summary>
        /// Obtient ou définit le type de la réaction.
        /// </summary>
        public ReactionType Type { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la réaction.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à la réaction.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à la réaction.
        /// </summary>
        public Citizen Citizen { get; set; }

        /// <summary>
        /// Obtient ou définit la révision associée à la réaction.
        /// </summary>
        public Revision Revision { get; set; }
    }
}
