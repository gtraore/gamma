using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IContractManager.
    /// </summary>
    public interface IContractManager
    {
        /// <summary>
        /// Crée un contrat.
        /// </summary>
        /// <param name="entity">Le contrat.</param>
        /// <returns>Le contrat créé.</returns>
        Task<ContractDetail> CreateAsync(ContractDetail entity);

        /// <summary>
        /// Modifie un contrat.
        /// </summary>
        /// <param name="entity">Le contrat.</param>
        /// <returns>Le contrat modifié.</returns>
        Task<ContractDetail> UpdateAsync(ContractDetail entity);

        /// <summary>
        /// Supprime un contrat.
        /// </summary>
        /// <param name="id">L'Id du contrat.</param>
        /// <returns>Le contrat supprimé.</returns>
        Task<Contract> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un contrat.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Contract, bool>> whereExpression);

        /// <summary>
        /// Obtient un contrat.
        /// </summary>
        /// <param name="id">L'Id du contrat.</param>
        /// <returns>Le contrat voulu.</returns>
        Task<ContractDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des contrats.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des contrats.</returns>
        DefaultSearchResults<ContractItem> GetContractListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
