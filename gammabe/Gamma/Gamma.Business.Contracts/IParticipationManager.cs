using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IParticipationManager.
    /// </summary>
    public interface IParticipationManager
    {
        /// <summary>
        /// Crée une participation.
        /// </summary>
        /// <param name="entity">La participation.</param>
        /// <returns>La participation créée.</returns>
        Task<ParticipationDetail> CreateAsync(ParticipationDetail entity);

        /// <summary>
        /// Modifie une participation.
        /// </summary>
        /// <param name="entity">La participation.</param>
        /// <returns>La participation modifiée.</returns>
        Task<ParticipationDetail> UpdateAsync(ParticipationDetail entity);

        /// <summary>
        /// Supprime une participation.
        /// </summary>
        /// <param name="id">L'Id de la participation.</param>
        /// <returns>La participation supprimée.</returns>
        Task<Participation> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une participation.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Participation, bool>> whereExpression);

        /// <summary>
        /// Obtient une participation.
        /// </summary>
        /// <param name="id">L'Id de la participation.</param>
        /// <returns>La participation voulue.</returns>
        Task<ParticipationDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des participations.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des participations.</returns>
        DefaultSearchResults<ParticipationItem> GetParticipationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
