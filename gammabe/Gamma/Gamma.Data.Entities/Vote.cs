using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un vote dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Vote
    {
        /// <summary>
        /// Obtient ou définit l'Id du vote.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du contrat associé au vote.
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au vote.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée au vote.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé au vote.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit l'expression du vote.
        /// </summary>
        public VoteExpression Expression { get; set; }

        /// <summary>
        /// Obtient ou définit la date de la dernière modification.
        /// </summary>
        public DateTime LastUpdate { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du vote.
        /// </summary>
        public VoteStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le contrat associé au vote.
        /// </summary>
        public Contract Contract { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au vote.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée au vote.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé au vote.
        /// </summary>
        public Citizen Citizen { get; set; }
    }
}
