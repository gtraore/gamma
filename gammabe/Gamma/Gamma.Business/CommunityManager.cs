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
    public class CommunityManager : ICommunityManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CommunityManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CommunityManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CommunityManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> CreateAsync(CommunityDetail entity, Guid requestingUserId)
        {
            var community = entity.ToNewEntity<CommunityDetail, Community>();
            community.InitiatingUserId = requestingUserId;
            community = await _uow.CommunityStore.CreateAsync(community);

            await _uow.CommunityAdministrationStore.CreateAsync(new CommunityAdministration 
            { 
                CommunityId = community.Id,
                UserId = requestingUserId
            });
            await _uow.JonctionStore.CreateAsync(new Jonction
            {
                CommunityId = community.Id,
                UserId = requestingUserId,
                Status = JonctionStatus.Active
            });

            var communityDetail = community.ToDetail<Community, CommunityDetail>();
			
            return communityDetail;
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> UpdateAsync(CommunityDetail entity)
        {
            var community = await _uow.CommunityStore.FindAsync(x => x.Id == entity.Id);

            community.Name = entity.Name;
            community.Description = entity.Description;
            community.Visibility = entity.Visibility;
            community.Status = entity.Status;

            await _uow.CommunityStore.UpdateAsync(community);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Community> DeleteAsync(Guid id)
        {
            var community = await _uow.CommunityStore.FindAsync(x => x.Id == id);
            community.Status = CommunityStatus.Deleted;
            community = await _uow.CommunityStore.UpdateAsync(community);
            return community;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Community, bool>> whereExpression)
        {
            return await _uow.CommunityStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> FindAsync(Guid id, Guid requestingUserId)
        {
            var community = await _uow.CommunityStore.FindAsync(id);
            var communityDetail = community.ToNewEntity<Community, CommunityDetail>();

            communityDetail.IsCommunityAdministrator = await _uow.CommunityAdministrationStore.ExistsAsync(x => x.CommunityId == community.Id && x.UserId == requestingUserId);
            communityDetail.IsCommunityUser = await _uow.JonctionStore.ExistsAsync(x => x.CommunityId == community.Id && x.UserId == requestingUserId && x.Status == JonctionStatus.Active);
            communityDetail.IsInvitedUser = await _uow.JonctionStore.ExistsAsync(x => x.CommunityId == community.Id && x.UserId == requestingUserId && x.Status == JonctionStatus.Invited);

            var administrations = await _uow.CommunityAdministrationStore.FindAllAsync(x => x.CommunityId == community.Id);

            foreach (CommunityAdministration a in administrations)
            {
                var user = await _uow.UserStore.FindAsync(a.UserId);
                var userItem = user.ToNewEntity<User, UserItem>();
                communityDetail.Administrators.Add(userItem);
            }

            var jonctions = await _uow.JonctionStore.FindAllAsync(x => x.CommunityId == community.Id);

            foreach (Jonction j in jonctions)
            {
                var user = await _uow.UserStore.FindAsync(j.UserId);
                var userItem = user.ToNewEntity<User, UserItem>();
                communityDetail.Users.Add(userItem);
            }

            var publications = await _uow.CommunityPublicationStore.FindAllAsync(x => x.CommunityId == community.Id);

            foreach (CommunityPublication p in publications)
            {
                var publicationItem = p.ToNewEntity<CommunityPublication, PublicationItem>();
                communityDetail.Publications.Add(publicationItem);
            }
	
	        var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == community.Id && x.ReferenceType == PhotoReferenceType.Community);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                communityDetail.Photos.Add(photoItem);
            }
	
	        var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == community.Id && x.ReferenceType == VideoReferenceType.Community);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                communityDetail.Videos.Add(videoItem);
            }

            return communityDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CommunityItem> GetCommunityListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCommunityQuery(filters);
            var filteredCommunities = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CommunityItem>();
            foreach (Community community in filteredCommunities)
            {
                rows.Add(new CommunityItem
                {
                    Id = community.Id,
                    Name = community.Name,
                    Description = community.Description,
                    VisibilityName = EnumUtils.GetNameOfCommunityVisibility(community.Visibility),
                    StatusName = EnumUtils.GetNameOfCommunityStatus(community.Status)
                });
            }

            return new DefaultSearchResults<CommunityItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Community> GetFilteredCommunityQuery(Dictionary<string, string> filters)
        {
            IQueryable<Community> communityQuery = _uow.CommunityStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        communityQuery = _uow.CommunityStore.FilterQuery(communityQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        communityQuery = _uow.CommunityStore.FilterQuery(communityQuery, x => x.Status == (CommunityStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return communityQuery;

        }

        /// <inheritdoc/>
        public DefaultSearchResults<CommunityItem> GetCommunityInvitationList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCommunityQuery(filters);

            IQueryable<Jonction> jonctionQuery = _uow.JonctionStore.GetQuery();
            var jonctionList = jonctionQuery.Where(x => x.UserId == requestingUserId && x.Status == JonctionStatus.Invited);
            var communityIdList = jonctionList.Select(c => c.CommunityId).ToList();
            filteredRequest = filteredRequest.Where(x => communityIdList.Contains(x.Id));

            var filteredCommunities = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CommunityItem>();
            foreach (Community community in filteredCommunities)
            {
                var communityItem = new CommunityItem
                {
                    Id = community.Id,
                    Name = community.Name,
                    Description = community.Description,
                    VisibilityName = EnumUtils.GetNameOfCommunityVisibility(community.Visibility),
                    StatusName = EnumUtils.GetNameOfCommunityStatus(community.Status)
                };

                rows.Add(communityItem);
            }

            return new DefaultSearchResults<CommunityItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CommunityItem> GetCommunitySuggestionList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCommunityQuery(filters);

            IQueryable<Jonction> jonctionQuery = _uow.JonctionStore.GetQuery();
            var jonctionList = jonctionQuery.Where(x => x.UserId == requestingUserId);
            var communityIdList = jonctionList.Select(c => c.CommunityId).ToList();
            filteredRequest = filteredRequest.Where(x => !communityIdList.Contains(x.Id));

            var filteredCommunities = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CommunityItem>();
            foreach (Community community in filteredCommunities)
            {
                var communityItem = new CommunityItem
                {
                    Id = community.Id,
                    Name = community.Name,
                    Description = community.Description,
                    VisibilityName = EnumUtils.GetNameOfCommunityVisibility(community.Visibility),
                    StatusName = EnumUtils.GetNameOfCommunityStatus(community.Status)
                };

                rows.Add(communityItem);
            }

            return new DefaultSearchResults<CommunityItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CommunityItem> GetCommunityList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCommunityQuery(filters);

            IQueryable<Jonction> jonctionQuery = _uow.JonctionStore.GetQuery();
            var jonctionList = jonctionQuery.Where(x => x.UserId == requestingUserId && x.Status == JonctionStatus.Active);
            var communityIdList = jonctionList.Select(c => c.CommunityId).ToList();
            filteredRequest = filteredRequest.Where(x => communityIdList.Contains(x.Id));

            var filteredCommunities = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CommunityItem>();
            foreach (Community community in filteredCommunities)
            {
                bool isAdmin = _uow.CommunityAdministrationStore.ExistsAsync(x => x.CommunityId == community.Id && x.UserId == requestingUserId).Result;

                var communityItem = new CommunityItem
                {
                    Id = community.Id,
                    Name = community.Name,
                    Description = community.Description,
                    VisibilityName = EnumUtils.GetNameOfCommunityVisibility(community.Visibility),
                    StatusName = EnumUtils.GetNameOfCommunityStatus(community.Status),
                    IsCommunityAdministrator = isAdmin
                };

                rows.Add(communityItem);
            }

            return new DefaultSearchResults<CommunityItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> SendInvitationsAsync(Guid id, Guid communityId, List<Guid> userIds, Guid requestingUserId)
        {
            foreach (var userId in userIds)
            {
                if (!(await _uow.JonctionStore.ExistsAsync(x => x.UserId == userId && x.CommunityId == communityId)))
                {
                    await _uow.JonctionStore.CreateAsync(new Jonction
                    {
                        CommunityId = communityId,
                        UserId = userId,
                        Status = JonctionStatus.Invited
                    });
                }
            }

            return await FindAsync(communityId, requestingUserId);
        }

        /// <inheritdoc/>
        public async Task<Jonction> JoinCommunityAsync(Guid id, Guid communityId)
        {
            Jonction jonction = await _uow.JonctionStore.FindAsync(x => x.UserId == id && x.CommunityId == communityId);

            if (jonction != null)
            {
                jonction.Status = JonctionStatus.Active;
                jonction = await _uow.JonctionStore.UpdateAsync(jonction);
            }
            else
            {
                jonction = await _uow.JonctionStore.CreateAsync(new Jonction
                {
                    CommunityId = communityId,
                    UserId = id,
                    Status = JonctionStatus.Active
                });
            }

            return jonction;
        }

        /// <inheritdoc/>
        public async Task<Jonction> AcceptInvitationAsync(Guid id, Guid communityId)
        {
            Jonction jonction = await _uow.JonctionStore.FindAsync(x => x.UserId == id && x.CommunityId == communityId);

            if (jonction != null)
            {
                jonction.Status = JonctionStatus.Active;
                jonction = await _uow.JonctionStore.UpdateAsync(jonction);
            }

            return jonction;
        }

        /// <inheritdoc/>
        public async Task<Jonction> DeclineInvitationAsync(Guid id, Guid communityId)
        {
            Jonction jonction = await _uow.JonctionStore.FindAsync(x => x.UserId == id && x.CommunityId == communityId);

            if (jonction != null)
            {
                jonction.Status = JonctionStatus.Inactive;
                jonction = await _uow.JonctionStore.UpdateAsync(jonction);
            }

            return jonction;
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> QuitCommunityAsync(Guid id, Guid communityId, Guid requestingUserId)
        {
            Jonction jonction = await _uow.JonctionStore.FindAsync(x => x.UserId == id && x.CommunityId == communityId);

            if (jonction != null)
            {
                jonction = await _uow.JonctionStore.DeleteAsync(jonction.Id);
            }

            return await FindAsync(communityId, requestingUserId);
        }

        /// <inheritdoc/>
        public async Task<CommunityDetail> DisableSuggestionAsync(Guid id, Guid communityId, Guid requestingUserId)
        {
            Jonction jonction = await _uow.JonctionStore.FindAsync(x => x.UserId == id && x.CommunityId == communityId);

            if (jonction != null)
            {
                jonction.Status = JonctionStatus.Inactive;
                jonction = await _uow.JonctionStore.UpdateAsync(jonction);
            }

            return await FindAsync(communityId, requestingUserId);
        }
    }
}
