using System;
using System.Collections.Generic;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un menu dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class MenuDetail
    {
        public MenuDetail()
        {
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            Dishes = new List<DishItem>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        /// <summary>
        /// Obtient ou définit l'Id du menu.
        /// </summary>
        public Guid Id { get; set; }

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

        public List<PhotoItem> Photos { get; }

        public List<VideoItem> Videos { get; }

        public List<DishItem> Dishes { get; }

        public List<CommentItem> Comments { get; }

        public List<ReactionItem> Reactions { get; }

        public List<ShareItem> Shares { get; }
    }
}
