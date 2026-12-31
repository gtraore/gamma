using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ICommunityManager.
    /// </summary>
    public interface ICommunityManager
    {
        /// <summary>
        /// Crée une communauté.
        /// </summary>
        /// <param name="entity">La communauté.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la création.</param>
        /// <returns>La communauté créée.</returns>
        Task<CommunityDetail> CreateAsync(CommunityDetail entity, Guid requestingUserId);

        /// <summary>
        /// Modifie une communauté.
        /// </summary>
        /// <param name="entity">La communauté.</param>
        /// <returns>La communauté modifiée.</returns>
        Task<CommunityDetail> UpdateAsync(CommunityDetail entity);

        /// <summary>
        /// Supprime une communauté.
        /// </summary>
        /// <param name="id">L'Id de la communauté.</param>
        /// <returns>La communauté supprimée.</returns>
        Task<Community> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une communauté.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Community, bool>> whereExpression);

        /// <summary>
        /// Obtient une communauté.
        /// </summary>
        /// <param name="id">L'Id de la communauté.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la recherche.</param>
        /// <returns>La communauté voulue.</returns>
        Task<CommunityDetail> FindAsync(Guid id, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des communautés.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        DefaultSearchResults<CommunityItem> GetCommunityListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des communautés pour lesquelles une invitation a été reçue.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        DefaultSearchResults<CommunityItem> GetCommunityInvitationList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des communautés suggérées.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        DefaultSearchResults<CommunityItem> GetCommunitySuggestionList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des communautés joints.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        DefaultSearchResults<CommunityItem> GetCommunityList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Envoie des invitations de jonction à une communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <param name="userIds">Les Ids des utilisateurs invités.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur envoyant les invitations.</param>
        /// <returns>La communauté modifiée.</returns>
        Task<CommunityDetail> SendInvitationsAsync(Guid id, Guid communityId, List<Guid> userIds, Guid requestingUserId);

        /// <summary>
        /// Demande une jonction à une communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <returns>La jonction demandée.</returns>
        Task<Jonction> JoinCommunityAsync(Guid id, Guid communityId);

        /// <summary>
        /// Accepte une invitation à une communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <returns>La jonction demandée.</returns>
        Task<Jonction> AcceptInvitationAsync(Guid id, Guid communityId);

        /// <summary>
        /// Refuse une invitation à une communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <returns>La jonction demandée.</returns>
        Task<Jonction> DeclineInvitationAsync(Guid id, Guid communityId);

        /// <summary>
        /// Quitte une communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant de quitter.</param>
        /// <returns>La communauté quittée.</returns>
        Task<CommunityDetail> QuitCommunityAsync(Guid id, Guid communityId, Guid requestingUserId);

        /// <summary>
        /// Désactive une suggestion de communauté.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="communityId">L'Id de la communauté.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la désactivation.</param>
        /// <returns>La communauté non désirée.</returns>
        Task<CommunityDetail> DisableSuggestionAsync(Guid id, Guid communityId, Guid requestingUserId);
    }
}
