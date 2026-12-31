using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un produit dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ProductItem
    {
        /// <summary>
        /// Obtient ou définit l'Id du produit.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du produit.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du produit.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo du produit.
        /// </summary>
        public string PhotoPath { get; set; }
		
        /// <summary>
        /// Obtient ou définit le poids du produit.
        /// </summary>
        public string Weight { get; set; }

        /// <summary>
        /// Obtient ou définit les dimensions du produit.
        /// </summary>
        public string Dimension { get; set; }
		
        /// <summary>
        /// Obtient ou définit la valeur du prix du produit.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la devise du prix du produit.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Obtient ou définit la valeur de l'indicateur du prix du produit.
        /// </summary>
        public string MeasureValue { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes positives du produit.
        /// </summary>
        public int PositiveCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du produit.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de la sélection.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie associée au produit.
        /// </summary>
        public string ProductCategoryName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du fournisseur associé au produit.
        /// </summary>
        public string ProviderName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'option de traitement du produit.
        /// </summary>
        public string ProcessOptionName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'unité de mesure de l'indicateur du prix du produit.
        /// </summary>
        public string MeasureUnitName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut du produit.
        /// </summary>
        public string StatusName { get; set; }
    }
}
