using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IToolManager.
    /// </summary>
    public interface IToolManager
    {
        /// <summary>
        /// Crée un outil.
        /// </summary>
        /// <param name="tool">Le outil.</param>
        /// <returns>Le outil créé.</returns>
        Task<ToolDetail> CreateAsync(ToolDetail tool);

        /// <summary>
        /// Modifie un outil.
        /// </summary>
        /// <param name="tool">Le outil.</param>
        /// <returns>Le outil modifié.</returns>
        Task<ToolDetail> UpdateAsync(ToolDetail tool);

        /// <summary>
        /// Modifie la photo d'un outil.
        /// </summary>
        /// <param name="id">L'Id de l'outil.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>Le outil modifié.</returns>
        Task<ToolDetail> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Supprime un outil.
        /// </summary>
        /// <param name="toolId">L'Id du outil.</param>
        /// <returns>Le outil supprimé.</returns>
        Task<Tool> DeleteAsync(Guid toolId);

        /// <summary>
        /// Vérifie l'existance d'un outil.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du outil.</returns>
        Task<bool> ExistsAsync(Expression<Func<Tool, bool>> whereExpression);

        /// <summary>
        /// Obtient un outil.
        /// </summary>
        /// <param name="id">L'Id du outil.</param>
        /// <returns>Le outil voulu.</returns>
        Task<ToolDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un outil.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le outil voulu.</returns>
        Task<ToolDetail> FindAsync(Expression<Func<Tool, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des outils.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des outils.</returns>
        DefaultSearchResults<ToolItem> GetToolListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
