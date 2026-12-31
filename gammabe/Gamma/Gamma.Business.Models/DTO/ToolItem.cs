using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un outil dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ToolItem
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'outil.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'outil.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description de l'outil.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo de l'outil.
        /// </summary>
        public string PhotoPath { get; set; }
		
        /// <summary>
        /// Obtient ou définit le poids de l'outil.
        /// </summary>
        public string Weight { get; set; }

        /// <summary>
        /// Obtient ou définit les dimensions de l'outil.
        /// </summary>
        public string Dimension { get; set; }
		
        /// <summary>
        /// Obtient ou définit la valeur du prix de l'outil.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la devise du prix de l'outil.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Obtient ou définit la valeur de l'indicateur du prix de l'outil.
        /// </summary>
        public string MeasureValue { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes positives de l'outil.
        /// </summary>
        public int PositiveCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes négatives de l'outil.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de la sélection.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie associée à l'outil.
        /// </summary>
        public string ToolCategoryName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du fournisseur associé à l'outil.
        /// </summary>
        public string ProviderName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'option de traitement de l'outil.
        /// </summary>
        public string ProcessOptionName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'unité de mesure de l'indicateur du prix de l'outil.
        /// </summary>
        public string MeasureUnitName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut de l'outil.
        /// </summary>
        public string StatusName { get; set; }
    }
}
