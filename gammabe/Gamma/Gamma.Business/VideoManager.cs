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
    public class VideoManager : IVideoManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(VideoManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="VideoManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public VideoManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<VideoDetail> CreateAsync(VideoDetail entity)
        {
            var video = entity.ToNewEntity<VideoDetail, Video>();
            video = await _uow.VideoStore.CreateAsync(video);
            var videoDetail = video.ToDetail<Video, VideoDetail>();
			
            return videoDetail;
        }

        /// <inheritdoc/>
        public async Task<VideoDetail> UpdateAsync(VideoDetail entity)
        {
            var video = await _uow.VideoStore.FindAsync(x => x.Id == entity.Id);

            video.ReferenceId = entity.ReferenceId;
            video.ReferenceType = entity.ReferenceType;
            video.Title = entity.Title;
            video.FilePath = entity.FilePath;
            video.Status = entity.Status;

            await _uow.VideoStore.UpdateAsync(video);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Video> DeleteAsync(Guid id)
        {
            var video = await _uow.VideoStore.FindAsync(x => x.Id == id);
            video.Status = VideoStatus.Deleted;
            video = await _uow.VideoStore.UpdateAsync(video);
            return video;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Video, bool>> whereExpression)
        {
            return await _uow.VideoStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<VideoDetail> FindAsync(Guid id)
        {
            var video = await _uow.VideoStore.FindAsync(id);
            var videoDetail = video.ToNewEntity<Video, VideoDetail>();

	        var comments = await _uow.VideoCommentStore.FindAllAsync(x => x.VideoId == video.Id);

            foreach (VideoComment c in comments)
            {
                var commentItem = c.ToNewEntity<VideoComment, CommentItem>();
                videoDetail.Comments.Add(commentItem);
            }
	
	        var reactions = await _uow.VideoReactionStore.FindAllAsync(x => x.VideoId == video.Id);

            foreach (VideoReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<VideoReaction, ReactionItem>();
                videoDetail.Reactions.Add(reactionItem);
            }
	
	        var shares = await _uow.VideoShareStore.FindAllAsync(x => x.VideoId == video.Id);

            foreach (VideoShare s in shares)
            {
                var shareItem = s.ToNewEntity<VideoShare, ShareItem>();
                videoDetail.Shares.Add(shareItem);
            }

            return videoDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<VideoItem> GetVideoListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredVideoQuery(filters);
            var filteredVideos = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<VideoItem>();
            foreach (Video video in filteredVideos)
            {
                rows.Add(new VideoItem
                {
                    Id = video.Id,
                    ReferenceId = video.ReferenceId,
                    ReferenceType = video.ReferenceType,
                    Title = video.Title,
                    FilePath = video.FilePath,
                    UserName = AccountUtils.GetUserFullName(video.User),
                    StatusName = EnumUtils.GetNameOfVideoStatus(video.Status)
                });
            }

            return new DefaultSearchResults<VideoItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Video> GetFilteredVideoQuery(Dictionary<string, string> filters)
        {
            IQueryable<Video> videoQuery = _uow.VideoStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        videoQuery = _uow.VideoStore.FilterQuery(videoQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "referenceId":
                        videoQuery = _uow.VideoStore.FilterQuery(videoQuery, x => x.ReferenceId == new Guid(filters[key]));
                        break;

                    case "referenceType":
                        videoQuery = _uow.VideoStore.FilterQuery(videoQuery, x => x.ReferenceType == (VideoReferenceType)int.Parse(filters[key]));
                        break;

                    case "title":
                        videoQuery = _uow.VideoStore.FilterQuery(videoQuery, x => x.Title.StartsWith(filters[key]));
                        break;

                    case "status":
                        videoQuery = _uow.VideoStore.FilterQuery(videoQuery, x => x.Status == (VideoStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return videoQuery;

        }
    }
}
