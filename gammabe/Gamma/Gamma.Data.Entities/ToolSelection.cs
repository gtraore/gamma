using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une sélection d'outil dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ToolSelection
    {
        /// <summary>
        /// Obtient ou définit l'Id de la sélection d'outil.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'outil de la sélection.
        /// </summary>
        public Guid ToolId { get; set; }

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
        /// Obtient ou définit l'outil de la sélection.
        /// </summary>
        public Tool Tool { get; set; }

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
