using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IPhotoManager.
    /// </summary>
    public interface IPhotoManager
    {
        /// <summary>
        /// Crée une photo.
        /// </summary>
        /// <param name="entity">La photo.</param>
        /// <returns>La photo créée.</returns>
        Task<PhotoDetail> CreateAsync(PhotoDetail entity);

        /// <summary>
        /// Modifie une photo.
        /// </summary>
        /// <param name="entity">La photo.</param>
        /// <returns>La photo modifiée.</returns>
        Task<PhotoDetail> UpdateAsync(PhotoDetail entity);

        /// <summary>
        /// Supprime une photo.
        /// </summary>
        /// <param name="id">L'Id de la photo.</param>
        /// <returns>La photo supprimée.</returns>
        Task<Photo> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une photo.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Photo, bool>> whereExpression);

        /// <summary>
        /// Obtient une photo.
        /// </summary>
        /// <param name="id">L'Id de la photo.</param>
        /// <returns>La photo voulue.</returns>
        Task<PhotoDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des photos.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des photos.</returns>
        DefaultSearchResults<PhotoItem> GetPhotoListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
