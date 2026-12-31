using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un niveau de besoin dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class NeedLevel
    {
        /// <summary>
        /// Obtient ou définit l'Id du niveau.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du niveau.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la position du niveau.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du niveau.
        /// </summary>
        public NeedLevelStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
