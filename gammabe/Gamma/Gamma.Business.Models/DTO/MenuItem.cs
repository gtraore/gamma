using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un menu dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class MenuItem
    {
        /// <summary>
        /// Obtient ou définit l'Id du menu.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du menu.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du menu.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du fournisseur associé au menu..
        /// </summary>
        public string ProviderName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut du menu.
        /// </summary>
        public string StatusName { get; set; }
    }
}
