using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Models.DTO;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class PhotoManager : IPhotoManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(PhotoManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PhotoManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public PhotoManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<PhotoDetail> CreateAsync(PhotoDetail entity)
        {
            var photo = entity.ToNewEntity<PhotoDetail, Photo>();
            photo = await _uow.PhotoStore.CreateAsync(photo);
            var photoDetail = photo.ToDetail<Photo, PhotoDetail>();
			
            return photoDetail;
        }

        /// <inheritdoc/>
        public async Task<PhotoDetail> UpdateAsync(PhotoDetail entity)
        {
            var photo = await _uow.PhotoStore.FindAsync(x => x.Id == entity.Id);

            photo.ReferenceId = entity.ReferenceId;
            photo.ReferenceType = entity.ReferenceType;
            photo.Title = entity.Title;
            photo.FilePath = entity.FilePath;
            photo.Status = entity.Status;

            await _uow.PhotoStore.UpdateAsync(photo);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Photo> DeleteAsync(Guid id)
        {
            var photo = await _uow.PhotoStore.FindAsync(x => x.Id == id);
            photo.Status = PhotoStatus.Deleted;
            photo = await _uow.PhotoStore.UpdateAsync(photo);
            return photo;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Photo, bool>> whereExpression)
        {
            return await _uow.PhotoStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<PhotoDetail> FindAsync(Guid id)
        {
            var photo = await _uow.PhotoStore.FindAsync(id);
            var photoDetail = photo.ToNewEntity<Photo, PhotoDetail>();

	        var comments = await _uow.PhotoCommentStore.FindAllAsync(x => x.PhotoId == photo.Id);

            foreach (PhotoComment c in comments)
            {
                var commentItem = c.ToNewEntity<PhotoComment, CommentItem>();
                photoDetail.Comments.Add(commentItem);
            }
	
	        var reactions = await _uow.PhotoReactionStore.FindAllAsync(x => x.PhotoId == photo.Id);

            foreach (PhotoReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<PhotoReaction, ReactionItem>();
                photoDetail.Reactions.Add(reactionItem);
            }
	
	        var shares = await _uow.PhotoShareStore.FindAllAsync(x => x.PhotoId == photo.Id);

            foreach (PhotoShare s in shares)
            {
                var shareItem = s.ToNewEntity<PhotoShare, ShareItem>();
                photoDetail.Shares.Add(shareItem);
            }

            return photoDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PhotoItem> GetPhotoListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPhotoQuery(filters);
            var filteredPhotos = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PhotoItem>();
            foreach (Photo photo in filteredPhotos)
            {
                rows.Add(new PhotoItem
                {
                    Id = photo.Id,
                    ReferenceId = photo.ReferenceId,
                    ReferenceType = photo.ReferenceType,
                    Title = photo.Title,
                    FilePath = photo.FilePath,
                    UserName = AccountUtils.GetUserFullName(photo.User),
                    StatusName = EnumUtils.GetNameOfPhotoStatus(photo.Status)
                });
            }

            return new DefaultSearchResults<PhotoItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Photo> GetFilteredPhotoQuery(Dictionary<string, string> filters)
        {
            IQueryable<Photo> photoQuery = _uow.PhotoStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        photoQuery = _uow.PhotoStore.FilterQuery(photoQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "referenceId":
                        photoQuery = _uow.PhotoStore.FilterQuery(photoQuery, x => x.ReferenceId == new Guid(filters[key]));
                        break;

                    case "referenceType":
                        photoQuery = _uow.PhotoStore.FilterQuery(photoQuery, x => x.ReferenceType == (PhotoReferenceType)int.Parse(filters[key]));
                        break;

                    case "title":
                        photoQuery = _uow.PhotoStore.FilterQuery(photoQuery, x => x.Title.StartsWith(filters[key]));
                        break;

                    case "status":
                        photoQuery = _uow.PhotoStore.FilterQuery(photoQuery, x => x.Status == (PhotoStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return photoQuery;

        }
    }
}
