using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un ingrédient dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Ingredient
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'ingrédient.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'ingrédient.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le type de l'ingrédient.
        /// </summary>
        public IngredientType Type { get; set; }
		
        /// <summary>
        /// Obtient ou définit le chemin de la photo de l'ingrédient.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de l'ingrédient.
        /// </summary>
        public IngredientStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
