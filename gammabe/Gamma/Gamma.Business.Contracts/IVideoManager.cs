using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IVideoManager.
    /// </summary>
    public interface IVideoManager
    {
        /// <summary>
        /// Crée une vidéo.
        /// </summary>
        /// <param name="entity">La vidéo.</param>
        /// <returns>La vidéo créée.</returns>
        Task<VideoDetail> CreateAsync(VideoDetail entity);

        /// <summary>
        /// Modifie une vidéo.
        /// </summary>
        /// <param name="entity">La vidéo.</param>
        /// <returns>La vidéo modifiée.</returns>
        Task<VideoDetail> UpdateAsync(VideoDetail entity);

        /// <summary>
        /// Supprime une vidéo.
        /// </summary>
        /// <param name="id">L'Id de la vidéo.</param>
        /// <returns>La vidéo supprimée.</returns>
        Task<Video> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une vidéo.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Video, bool>> whereExpression);

        /// <summary>
        /// Obtient une vidéo.
        /// </summary>
        /// <param name="id">L'Id de la vidéo.</param>
        /// <returns>La vidéo voulue.</returns>
        Task<VideoDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des vidéos.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des vidéos.</returns>
        DefaultSearchResults<VideoItem> GetVideoListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
