using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une hiérarchie de norme dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ContractLevel
    {
        /// <summary>
        /// Obtient ou définit l'Id de la hiérarchie.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la hiérarchie.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la position de la hiérarchie.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la hiérarchie.
        /// </summary>
        public ContractLevelStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
