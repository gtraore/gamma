using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une sélection de plat dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DishSelection
    {
        /// <summary>
        /// Obtient ou définit l'Id de la sélection de plat.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du plat de la sélection.
        /// </summary>
        public Guid DishId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du panier de la sélection.
        /// </summary>
        public Guid? BasketId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la commande de la sélection.
        /// </summary>
        public Guid? CommandId { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de la sélection.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtient ou définit les instructions de la sélection.
        /// </summary>
        public string Instruction { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le plat de la sélection.
        /// </summary>
        public Dish Dish { get; set; }

        /// <summary>
        /// Obtient ou définit le panier de la sélection.
        /// </summary>
        public Basket Basket { get; set; }

        /// <summary>
        /// Obtient ou définit la commande de la sélection.
        /// </summary>
        public Command Command { get; set; }
    }
}
