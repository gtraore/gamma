using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une photo dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Photo
    {
        /// <summary>
        /// Obtient ou définit l'Id de la photo.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la photo.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la référence associée à la photo.
        /// </summary>
        public Guid ReferenceId { get; set; }

        /// <summary>
        /// Obtient ou définit le type de référence de la photo.
        /// </summary>
        public PhotoReferenceType ReferenceType { get; set; }

        /// <summary>
        /// Obtient ou définit le titre de la photo.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin physique de la photo.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la photo.
        /// </summary>
        public PhotoStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la photo.
        /// </summary>
        public User User { get; set; }
    }
}
