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
    /// Interface de IMessageManager.
    /// </summary>
    public interface IMessageManager
    {
        /// <summary>
        /// Recherche une conversation de groupe.
        /// </summary>
        /// <param name="userIds">La liste des id des utilisateurs.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la création.</param>
        /// <returns>La conversation voulue.</returns>
        Task<GroupConversation> SearchGroupConversationAsync(List<Guid> userIds, Guid requestingUserId);

        /// <summary>
        /// Recherche une conversation entre personnes.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la création.</param>
        /// <returns>La conversation voulue.</returns>
        Task<PersonConversation> SearchPersonConversationAsync(Guid userId, Guid requestingUserId);

        /// <summary>
        /// Recherche une conversation avec les communautés.
        /// </summary>
        /// <param name="communityId">L'id de la communauté.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la création.</param>
        /// <returns>La conversation voulue.</returns>
        Task<CommunityConversation> SearchCommunityConversationAsync(Guid communityId, Guid requestingUserId);

        /// <summary>
        /// Crée un message.
        /// </summary>
        /// <param name="entity">Le message.</param>
        /// <returns>Le message créé.</returns>
        Task<MessageItem> CreateAsync(MessageDetail entity);

        /// <summary>
        /// Modifie un message.
        /// </summary>
        /// <param name="entity">Le message.</param>
        /// <returns>Le message modifié.</returns>
        Task<MessageDetail> UpdateAsync(MessageDetail entity);

        /// <summary>
        /// Supprime un message.
        /// </summary>
        /// <param name="id">L'Id du message.</param>
        /// <param name="type">Le type de message.</param>
        /// <returns>L'id du message supprimé.</returns>
        Task<Guid> DeleteAsync(Guid id, MessageType type);

        /// <summary>
        /// Obtient un message.
        /// </summary>
        /// <param name="id">L'Id du message.</param>
        /// <param name="type">Le type de message.</param>
        /// <returns>Le message voulu.</returns>
        Task<MessageDetail> FindAsync(Guid id, MessageType type);

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <returns>La conversation voulue.</returns>
        Task<ConversationItem> GetGroupConversationAsync(Guid id);

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur de la requête.</param>
        /// <returns>La conversation voulue.</returns>
        Task<ConversationItem> GetPersonConversationAsync(Guid id, Guid requestingUserId);

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <returns>La conversation voulue.</returns>
        Task<ConversationItem> GetCommunityConversationAsync(Guid id);

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur de la requête.</param>
        /// <returns>La liste des messages.</returns>
        DefaultSearchResults<ConversationItem> GetGroupConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur de la requête.</param>
        /// <returns>La liste des messages.</returns>
        DefaultSearchResults<ConversationItem> GetPersonConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur de la requête.</param>
        /// <returns>La liste des messages.</returns>
        DefaultSearchResults<ConversationItem> GetCommunityConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des messages.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type de message.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur de la requête.</param>
        /// <returns>La liste des messages.</returns>
        DefaultSearchResults<MessageItem> GetMessageListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, MessageType type, Guid requestingUserId);
    }
}
