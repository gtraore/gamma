using System;
using System.Collections.Generic;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un outil dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ToolDetail
    {
        public ToolDetail()
        {
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            Promotions = new List<PromotionItem>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        /// <summary>
        /// Obtient ou définit l'Id de l'outil.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la catégorie associée à l'outil.
        /// </summary>
        public Guid ToolCategoryId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur associé à l'outil.
        /// </summary>
        public Guid ProviderId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'outil.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description de l'outil.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo de l'outil.
        /// </summary>
        public string PhotoPath { get; set; }
		
        /// <summary>
        /// Obtient ou définit le poids de l'outil.
        /// </summary>
        public string Weight { get; set; }

        /// <summary>
        /// Obtient ou définit les dimensions de l'outil.
        /// </summary>
        public string Dimension { get; set; }
		
        /// <summary>
        /// Obtient ou définit la valeur du prix de l'outil.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la devise du prix de l'outil.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Obtient ou définit l'option de traitement de l'outil.
        /// </summary>
        public CommandProcessOption ProcessOption { get; set; }
		
        /// <summary>
        /// Obtient ou définit l'unité de mesure de l'indicateur du prix de l'outil.
        /// </summary>
        public MeasureUnit MeasureUnit { get; set; }

        /// <summary>
        /// Obtient ou définit la valeur de l'indicateur du prix de l'outil.
        /// </summary>
        public string MeasureValue { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes positives de l'outil.
        /// </summary>
        public int PositiveCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes négatives de l'outil.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de la sélection.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtient ou définit les instructions de la sélection.
        /// </summary>
        public string Instruction { get; set; }

        /// <summary>
        /// Obtient ou définit le type d'article.
        /// </summary>
        public ArticleType Type { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de l'outil.
        /// </summary>
        public ToolStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public List<PhotoItem> Photos { get; }
        public List<VideoItem> Videos { get; }
        public List<PromotionItem> Promotions { get; }
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
