using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ITemplateManager.
    /// </summary>
    public interface ITemplateManager
    {
        /// <summary>
        /// Ajoute un template.
        /// </summary>
        /// <param name="template">Le template.</param>
        /// <returns>Le template ajouté.</returns>
        Task<Template> AddAsync(Template template);

        /// <summary>
        /// Modifie un template.
        /// </summary>
        /// <param name="template">Le template.</param>
        /// <returns>Le template modifié.</returns>
        Task<Template> UpdateAsync(Template template);

        /// <summary>
        /// Supprime un template.
        /// </summary>
        /// <param name="templateId">L'Id du template.</param>
        /// <returns>Le template supprimé.</returns>
        Task<Template> DeleteAsync(Guid templateId);

        /// <summary>
        /// Obtient la liste des templates.
        /// </summary>
        /// <returns>La liste des templates.</returns>
        Task<IEnumerable<Template>> GetTemplateListAsync();

        /// <summary>
        /// Obtient la liste des templates personnalisés.
        /// </summary>
        /// <returns>La liste des templates personnalisés.</returns>
        Task<IEnumerable<Template>> GetCustomTemplateListAsync();

        /// <summary>
        /// Vérifie l'existance d'un template.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Template, bool>> whereExpression);

        /// <summary>
        /// Obtient un template.
        /// </summary>
        /// <param name="id">L'Id du template.</param>
        /// <returns>Le template voulu.</returns>
        Task<Template> GetAsync(Guid id);

        /// <summary>
        /// Obtient la liste des templates.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des templates.</returns>
        DefaultSearchResults<Template> GetTemplateListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
