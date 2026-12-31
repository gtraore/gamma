using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un menu dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Menu
    {
        /// <summary>
        /// Obtient ou définit l'Id du menu.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au menu.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur associé au menu.
        /// </summary>
        public Guid ProviderId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du menu.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du menu.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du menu.
        /// </summary>
        public MenuStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au menu.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit le fournisseur associé au menu.
        /// </summary>
        public Provider Provider { get; set; }
    }
}
