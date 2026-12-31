using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un plat dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DishItem
    {
        /// <summary>
        /// Obtient ou définit l'Id du plat.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du plat.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du plat.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo du plat.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Obtient ou définit la valeur du prix du plat.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la devise du prix du plat.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes positives du plat.
        /// </summary>
        public int PositiveCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du plat.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit la possibilité de personaliser le plat.
        /// </summary>
        public bool Customizable { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de la sélection.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du menu associé au plat.
        /// </summary>
        public string MenuName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie associée au plat.
        /// </summary>
        public string DishCategoryName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du fournisseur associé au plat.
        /// </summary>
        public string ProviderName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'option de traitement du plat.
        /// </summary>
        public string ProcessOptionName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut du plat.
        /// </summary>
        public string StatusName { get; set; }
    }
}
