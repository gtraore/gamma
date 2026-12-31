using System;
using System.Collections.Generic;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente une promotion dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class PromotionDetail
    {
        public PromotionDetail()
        {
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        /// <summary>
        /// Obtient ou définit l'Id de la promotion.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur associé à la promotion.
        /// </summary>
        public Guid ProviderId { get; set; }

        /// <summary>
        /// Obtient ou définit le type de promotion.
        /// </summary>
        public PromotionType Type { get; set; }

        /// <summary>
        /// Obtient ou définit la description de la promotion.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo de la promotion.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Obtient ou définit la date de fin de la promotion.
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Obtient ou définit la date de début de la promotion.
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du plat de la promotion.
        /// </summary>
        public Guid? DishId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du produit de la promotion.
        /// </summary>
        public Guid? ProductId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'outil de la promotion.
        /// </summary>
        public Guid? ToolId { get; set; }

        /// <summary>
        /// Obtient ou définit le montant de rabais.
        /// </summary>
        public decimal? DiscoutAmount { get; set; }

        /// <summary>
        /// Obtient ou définit le taux de rabais.
        /// </summary>
        public int? DiscoutRate { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre commandé.
        /// </summary>
        public int? OrderQuantity { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre offert.
        /// </summary>
        public int? OfferQuantity { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de la promotion.
        /// </summary>
        public PromotionStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public List<PhotoItem> Photos { get; }

        public List<VideoItem> Videos { get; }

        public List<CommentItem> Comments { get; }

        public List<ReactionItem> Reactions { get; }

        public List<ShareItem> Shares { get; }
    }
}
