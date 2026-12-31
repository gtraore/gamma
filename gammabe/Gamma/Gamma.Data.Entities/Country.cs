using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un pays dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Country
    {
        /// <summary>
        /// Obtient ou définit l'Id du pays.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du pays.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la ligne directrice du pays.
        /// </summary>
        public string Guidline { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du pays.
        /// </summary>
        public CountryStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
