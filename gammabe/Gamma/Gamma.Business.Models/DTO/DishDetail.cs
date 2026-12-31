using System;
using System.Collections.Generic;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un plat dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DishDetail
    {
        public DishDetail()
        {
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            Promotions = new List<PromotionItem>();
            PossibleIngredients = new List<DishIngredient>();
            SelectedIngredients = new List<Ingredient>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        /// <summary>
        /// Obtient ou définit l'Id du plat.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du menu associé au plat.
        /// </summary>
        public Guid MenuId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de la catégorie associée au plat.
        /// </summary>
        public Guid DishCategoryId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur associé au plat.
        /// </summary>
        public Guid ProviderId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du plat.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit la description du plat.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo du plat.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Obtient ou définit la valeur du prix du plat.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la devise du prix du plat.
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Obtient ou définit l'option de traitement du plat.
        /// </summary>
        public CommandProcessOption ProcessOption { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes positives du plat.
        /// </summary>
        public int PositiveCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du plat.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit la possibilité de personaliser le plat.
        /// </summary>
        public bool Customizable { get; set; }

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
        /// Obtient ou définit le statut du plat.
        /// </summary>
        public DishStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public List<PhotoItem> Photos { get; }

        public List<VideoItem> Videos { get; }

        public List<PromotionItem> Promotions { get; }

        public List<DishIngredient> PossibleIngredients { get; }

        public List<Ingredient> SelectedIngredients { get; }

        public List<CommentItem> Comments { get; }

        public List<ReactionItem> Reactions { get; }

        public List<ShareItem> Shares { get; }
    }
}
