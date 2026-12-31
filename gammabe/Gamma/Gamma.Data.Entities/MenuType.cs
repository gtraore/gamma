using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un type de menu dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class MenuType
    {
        /// <summary>
        /// Obtient ou définit l'Id du type de menu.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du type de menu.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du type de menu.
        /// </summary>
        public MenuTypeStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
