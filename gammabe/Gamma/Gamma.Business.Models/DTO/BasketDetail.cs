using System;
using System.Collections.Generic;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un panier dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class BasketDetail
    {
        public BasketDetail()
        {
            SelectedDishes = new List<DishSelection>();
            SelectedProducts = new List<ProductSelection>();
            SelectedTools = new List<ToolSelection>();
        }

        /// <summary>
        /// Obtient ou définit l'Id du panier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur du panier.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du panier.
        /// </summary>
        public BasketStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public List<DishSelection> SelectedDishes { get; }

        public List<ProductSelection> SelectedProducts { get; }

        public List<ToolSelection> SelectedTools { get; }
    }
}
