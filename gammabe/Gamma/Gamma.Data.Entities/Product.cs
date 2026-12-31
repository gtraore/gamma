using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un produit dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Product
    {
        /// <summary>
        /// Obtient ou définit l'Id du produit.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la catégorie associée au produit.
        /// </summary>
        public Guid ProductCategoryId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au produit.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur associé au produit.
        /// </summary>
        public Guid ProviderId { get; set; }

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
        /// Obtient ou définit l'option de traitement du produit.
        /// </summary>
        public CommandProcessOption ProcessOption { get; set; }
		
        /// <summary>
        /// Obtient ou définit l'unité de mesure de l'indicateur du prix du produit.
        /// </summary>
        public MeasureUnit MeasureUnit { get; set; }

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
        /// Obtient ou définit le statut du produit.
        /// </summary>
        public ProductStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la catégorie associée au produit.
        /// </summary>
        public ProductCategory ProductCategory { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au produit.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit le fournisseur associé au produit.
        /// </summary>
        public Provider Provider { get; set; }
    }
}
