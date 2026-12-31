using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une association de plat et d'ingrédient dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DishIngredient
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'association.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du plat de l'association.
        /// </summary>
        public Guid DishId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'ingrédient de l'association.
        /// </summary>
        public Guid IngredientId { get; set; }

        /// <summary>
        /// Obtient ou définit l'option de l'association.
        /// </summary>
        public IncludeIngredientOption IncludeOption { get; set; }

        /// <summary>
        /// Obtient ou définit le prix de l'association.
        /// </summary>
        public decimal IncludePricing { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le plat de l'association.
        /// </summary>
        public Dish Dish { get; set; }

        /// <summary>
        /// Obtient ou définit l'ingrédient de l'association.
        /// </summary>
        public Ingredient Ingredient { get; set; }
    }
}
