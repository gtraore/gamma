using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un groupe d'activités dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class NeedProcess
    {
        /// <summary>
        /// Obtient ou définit l'Id du groupe.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du niveau associé au groupe.
        /// </summary>
        public Guid NeedLevelId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du groupe.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du groupe.
        /// </summary>
        public NeedProcessStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit le niveau associé au groupe.
        /// </summary>
        public NeedLevel NeedLevel { get; set; }
    }
}
