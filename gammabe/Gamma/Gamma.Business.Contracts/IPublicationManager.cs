using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IPublicationManager.
    /// </summary>
    public interface IPublicationManager
    {
        /// <summary>
        /// Crée une publication.
        /// </summary>
        /// <param name="entity">La publication.</param>
        /// <returns>La publication créée.</returns>
        Task<PublicationDetail> CreateAsync(PublicationDetail entity);

        /// <summary>
        /// Modifie une publication.
        /// </summary>
        /// <param name="entity">La publication.</param>
        /// <returns>La publication modifiée.</returns>
        Task<PublicationDetail> UpdateAsync(PublicationDetail entity);

        /// <summary>
        /// Supprime une publication.
        /// </summary>
        /// <param name="id">L'Id de la publication.</param>
        /// <param name="type">Le type de publication.</param>
        /// <returns>L'id de la publication supprimée.</returns>
        Task<Guid> DeleteAsync(Guid id, PublicationType type);

        /// <summary>
        /// Obtient une publication.
        /// </summary>
        /// <param name="id">L'Id de la publication.</param>
        /// <param name="type">Le type de publication.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>La publication voulue.</returns>
        Task<PublicationDetail> FindAsync(Guid id, PublicationType type, Guid requestingUserId);

        /// <summary>
        /// Obtient une publication.
        /// </summary>
        /// <param name="id">L'Id de la publication.</param>
        /// <param name="type">Le type de publication.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>La publication voulue.</returns>
        Task<PublicationItem> GetPublicationItem(Guid id, PublicationType type, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des publications.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type de publication.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>La liste des publications.</returns>
        DefaultSearchResults<PublicationItem> GetPublicationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, PublicationType type, Guid requestingUserId);
    }
}
