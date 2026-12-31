using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IEventManager.
    /// </summary>
    public interface IEventManager
    {
        /// <summary>
        /// Crée un événement.
        /// </summary>
        /// <param name="entity">L'événement.</param>
        /// <returns>L'événement créé.</returns>
        Task<EventDetail> CreateAsync(EventDetail entity);

        /// <summary>
        /// Modifie un événement.
        /// </summary>
        /// <param name="entity">L'événement.</param>
        /// <returns>L'événement modifié.</returns>
        Task<EventDetail> UpdateAsync(EventDetail entity);

        /// <summary>
        /// Supprime un événement.
        /// </summary>
        /// <param name="id">L'Id de l'événement.</param>
        /// <returns>L'événement supprimé.</returns>
        Task<Event> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un événement.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Event, bool>> whereExpression);

        /// <summary>
        /// Obtient un événement.
        /// </summary>
        /// <param name="id">L'Id de l'événement.</param>
        /// <returns>L'événement voulu.</returns>
        Task<EventDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des événements.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des événements.</returns>
        DefaultSearchResults<EventItem> GetEventListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
