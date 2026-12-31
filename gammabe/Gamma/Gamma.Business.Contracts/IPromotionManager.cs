using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IPromotionManager.
    /// </summary>
    public interface IPromotionManager
    {
        /// <summary>
        /// Crée une promotion.
        /// </summary>
        /// <param name="promotion">La promotion.</param>
        /// <returns>La promotion créée.</returns>
        Task<PromotionDetail> CreateAsync(PromotionDetail promotion);
		
        /// <summary>
        /// Modifie une promotion.
        /// </summary>
        /// <param name="promotion">La promotion.</param>
        /// <returns>La promotion modifiée.</returns>
        Task<PromotionDetail> UpdateAsync(PromotionDetail promotion);

        /// <summary>
        /// Modifie la photo d'une promotion.
        /// </summary>
        /// <param name="id">L'Id de la promotion.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>La promotion modifiée.</returns>
        Task<PromotionDetail> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Supprime une promotion.
        /// </summary>
        /// <param name="promotionId">L'Id de la promotion.</param>
        /// <returns>La promotion supprimée.</returns>
        Task<Promotion> DeleteAsync(Guid promotionId);

        /// <summary>
        /// Vérifie l'existance d'une promotion.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de la promotion.</returns>
        Task<bool> ExistsAsync(Expression<Func<Promotion, bool>> whereExpression);

        /// <summary>
        /// Obtient une promotion.
        /// </summary>
        /// <param name="id">L'Id de la promotion.</param>
        /// <returns>La promotion voulue.</returns>
        Task<PromotionDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient une promotion.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La promotion voulue.</returns>
        Task<PromotionDetail> FindAsync(Expression<Func<Promotion, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des promotions.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des promotions.</returns>
        DefaultSearchResults<PromotionItem> GetPromotionListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
