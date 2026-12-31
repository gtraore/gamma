using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une catégorie de produit dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ProductCategory
    {
        /// <summary>
        /// Obtient ou définit l'Id de la catégorie de produit.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie de produit.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le statut la catégorie de produit.
        /// </summary>
        public ProductCategoryStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
