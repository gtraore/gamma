using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ICitizenManager.
    /// </summary>
    public interface ICitizenManager
    {
        /// <summary>
        /// Crée un citoyen.
        /// </summary>
        /// <param name="entity">Le citoyen.</param>
        /// <returns>Le citoyen créé.</returns>
        Task<CitizenDetail> CreateAsync(CitizenDetail entity);

        /// <summary>
        /// Modifie un citoyen.
        /// </summary>
        /// <param name="entity">Le citoyen.</param>
        /// <returns>Le citoyen modifié.</returns>
        Task<CitizenDetail> UpdateAsync(CitizenDetail entity);

        /// <summary>
        /// Supprime un citoyen.
        /// </summary>
        /// <param name="id">L'Id du citoyen.</param>
        /// <returns>Le citoyen supprimé.</returns>
        Task<Citizen> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un citoyen.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Citizen, bool>> whereExpression);

        /// <summary>
        /// Obtient un citoyen.
        /// </summary>
        /// <param name="id">L'Id du citoyen.</param>
        /// <returns>Le citoyen voulu.</returns>
        Task<CitizenDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des citoyens.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des citoyens.</returns>
        DefaultSearchResults<CitizenItem> GetCitizenListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
