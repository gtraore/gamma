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
    /// Interface de ICommentManager.
    /// </summary>
    public interface ICommentManager
    {
        /// <summary>
        /// Crée un commentaire.
        /// </summary>
        /// <param name="entity">Le commentaire.</param>
        /// <returns>Le commentaire créé.</returns>
        Task<CommentDetail> CreateAsync(CommentDetail entity);

        /// <summary>
        /// Modifie un commentaire.
        /// </summary>
        /// <param name="entity">Le commentaire.</param>
        /// <returns>Le commentaire modifié.</returns>
        Task<CommentDetail> UpdateAsync(CommentDetail entity);

        /// <summary>
        /// Supprime un commentaire.
        /// </summary>
        /// <param name="id">L'Id du commentaire.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>L'id du commentaire supprimé.</returns>
        Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient un commentaire.
        /// </summary>
        /// <param name="id">L'Id du commentaire.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>Le commentaire voulu.</returns>
        Task<CommentDetail> FindAsync(Guid id, InteractionReferenceType type, Guid requestingUserId);

        /// <summary>
        /// Obtient un commentaire.
        /// </summary>
        /// <param name="id">L'Id du commentaire.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>Le commentaire voulu.</returns>
        Task<CommentItem> GetCommentItem(Guid id, InteractionReferenceType type, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des commentaires.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur faisant la requête.</param>
        /// <returns>La liste des commentaires.</returns>
        DefaultSearchResults<CommentItem> GetCommentListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type, Guid requestingUserId);
    }
}
