using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un partage d'une vidéo dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class VideoShare
    {
        /// <summary>
        /// Obtient ou définit l'Id du partage.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au partage.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la vidéo associée au partage.
        /// </summary>
        public Guid VideoId { get; set; }

        /// <summary>
        /// Obtient ou définit le type du partage.
        /// </summary>
        public ShareType Type { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au partage.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la vidéo associée au partage.
        /// </summary>
        public Video Video { get; set; }
    }
}
