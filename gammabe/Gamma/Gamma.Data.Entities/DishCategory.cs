using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une catégorie de plat dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DishCategory
    {
        /// <summary>
        /// Obtient ou définit l'Id de la catégorie de plat.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie de plat.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le statut la catégorie de plat.
        /// </summary>
        public DishCategoryStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
