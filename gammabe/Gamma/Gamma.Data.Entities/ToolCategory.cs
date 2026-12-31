using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une catégorie d'outil dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ToolCategory
    {
        /// <summary>
        /// Obtient ou définit l'Id de la catégorie d'outil.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la catégorie d'outil.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le statut la catégorie d'outil.
        /// </summary>
        public ToolCategoryStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
