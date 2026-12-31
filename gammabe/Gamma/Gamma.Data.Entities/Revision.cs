using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une révision dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Revision
    {
        /// <summary>
        /// Obtient ou définit l'Id de la révision.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du contrat associé à la révision.
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la révision.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la personne associée à la révision.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du citoyen associé à la révision.
        /// </summary>
        public Guid CitizenId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la hiérarchie associée à la révision.
        /// </summary>
        public Guid ContractLevelId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du niveau associé à la révision.
        /// </summary>
        public Guid NeedLevelId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du groupe associé à la révision.
        /// </summary>
        public Guid NeedProcessId { get; set; }

        /// <summary>
        /// Obtient ou définit le contenu de la révision.
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Obtient ou définit la date de la dernière modification.
        /// </summary>
        public DateTime LastUpdate { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la révision.
        /// </summary>
        public RevisionStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le contrat associé à la révision.
        /// </summary>
        public Contract Contract { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la révision.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la personne associée à la révision.
        /// </summary>
        public Person Person { get; set; }

        /// <summary>
        /// Obtient ou définit le citoyen associé à la révision.
        /// </summary>
        public Citizen Citizen { get; set; }

        /// <summary>
        /// Obtient ou définit la hiérarchie associée à la révision.
        /// </summary>
        public ContractLevel ContractLevel { get; set; }

        /// <summary>
        /// Obtient ou définit le niveau associé à la révision.
        /// </summary>
        public NeedLevel NeedLevel { get; set; }

        /// <summary>
        /// Obtient ou définit le groupe associé à la révision.
        /// </summary>
        public NeedProcess NeedProcess { get; set; }
    }
}
