using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un panier dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class BasketItem
    {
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
    }
}
