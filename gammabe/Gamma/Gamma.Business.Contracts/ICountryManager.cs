using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ICountryManager.
    /// </summary>
    public interface ICountryManager
    {
        /// <summary>
        /// Crée un pays.
        /// </summary>
        /// <param name="entity">Le pays.</param>
        /// <returns>Le pays créé.</returns>
        Task<CountryDetail> CreateAsync(CountryDetail entity);

        /// <summary>
        /// Modifie un pays.
        /// </summary>
        /// <param name="entity">Le pays.</param>
        /// <returns>Le pays modifié.</returns>
        Task<CountryDetail> UpdateAsync(CountryDetail entity);

        /// <summary>
        /// Supprime un pays.
        /// </summary>
        /// <param name="id">L'Id du pays.</param>
        /// <returns>Le pays supprimé.</returns>
        Task<Country> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un pays.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Country, bool>> whereExpression);

        /// <summary>
        /// Obtient un pays.
        /// </summary>
        /// <param name="id">L'Id du pays.</param>
        /// <returns>Le pays voulu.</returns>
        Task<CountryDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des payss.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des payss.</returns>
        DefaultSearchResults<CountryItem> GetCountryListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
