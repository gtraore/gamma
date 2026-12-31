using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IToolCategoryManager.
    /// </summary>
    public interface IToolCategoryManager
    {
        /// <summary>
        /// Crée une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategory">La catégorie d'outil.</param>
        /// <returns>La catégorie d'outil créé.</returns>
        Task<ToolCategory> CreateAsync(ToolCategory toolCategory);
		
        /// <summary>
        /// Modifie une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategory">La catégorie d'outil.</param>
        /// <returns>La catégorie d'outil modifié.</returns>
        Task<ToolCategory> UpdateAsync(ToolCategory toolCategory);

        /// <summary>
        /// Supprime une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategoryId">L'Id de la catégorie d'outil.</param>
        /// <returns>La catégorie d'outil supprimé.</returns>
        Task<ToolCategory> DeleteAsync(Guid toolCategoryId);

        /// <summary>
        /// Obtient la liste des catégories d'outil.
        /// </summary>
        /// <returns>La liste des catégories d'outil.</returns>
        Task<IEnumerable<ToolCategory>> AllAsync();

        /// <summary>
        /// Vérifie l'existance d'une catégorie d'outil.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de la catégorie d'outil.</returns>
        Task<bool> ExistsAsync(Expression<Func<ToolCategory, bool>> whereExpression);

        /// <summary>
        /// Obtient une catégorie d'outil.
        /// </summary>
        /// <param name="id">L'Id de la catégorie d'outil.</param>
        /// <returns>La catégorie d'outil voulu.</returns>
        Task<ToolCategory> FindAsync(Guid id);

        /// <summary>
        /// Obtient une catégorie d'outil.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La catégorie d'outil voulu.</returns>
        Task<ToolCategory> FindAsync(Expression<Func<ToolCategory, bool>> whereExpression);
    }
}
