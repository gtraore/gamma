using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IContractLevelManager.
    /// </summary>
    public interface IContractLevelManager
    {
        /// <summary>
        /// Crée une hiérarchie.
        /// </summary>
        /// <param name="entity">La hiérarchie.</param>
        /// <returns>La hiérarchie créée.</returns>
        Task<ContractLevelDetail> CreateAsync(ContractLevelDetail entity);

        /// <summary>
        /// Modifie une hiérarchie.
        /// </summary>
        /// <param name="entity">La hiérarchie.</param>
        /// <returns>La hiérarchie modifiée.</returns>
        Task<ContractLevelDetail> UpdateAsync(ContractLevelDetail entity);

        /// <summary>
        /// Supprime une hiérarchie.
        /// </summary>
        /// <param name="id">L'Id de la hiérarchie.</param>
        /// <returns>La hiérarchie supprimée.</returns>
        Task<ContractLevel> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une hiérarchie.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<ContractLevel, bool>> whereExpression);

        /// <summary>
        /// Obtient une hiérarchie.
        /// </summary>
        /// <param name="id">L'Id de la hiérarchie.</param>
        /// <returns>La hiérarchie voulue.</returns>
        Task<ContractLevelDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des hiérarchies.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des hiérarchies.</returns>
        DefaultSearchResults<ContractLevelItem> GetContractLevelListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
