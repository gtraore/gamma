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
    public class GroupManager : IGroupManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(GroupManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="GroupManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public GroupManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<GroupDetail> CreateAsync(GroupDetail entity, Guid requestingUserId)
        {
            var group = entity.ToNewEntity<GroupDetail, Group>();
            group.InitiatingUserId = requestingUserId;
            group = await _uow.GroupStore.CreateAsync(group);
            var groupDetail = group.ToDetail<Group, GroupDetail>();
			
            return groupDetail;
        }

        /// <inheritdoc/>
        public async Task<GroupDetail> UpdateAsync(GroupDetail entity)
        {
            var group = await _uow.GroupStore.FindAsync(x => x.Id == entity.Id);

            group.Name = entity.Name;
            group.Description = entity.Description;
            group.Status = entity.Status;

            await _uow.GroupStore.UpdateAsync(group);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Group> DeleteAsync(Guid id)
        {
            var group = await _uow.GroupStore.FindAsync(x => x.Id == id);
            group.Status = GroupStatus.Deleted;
            group = await _uow.GroupStore.UpdateAsync(group);
            return group;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Group, bool>> whereExpression)
        {
            return await _uow.GroupStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<GroupDetail> FindAsync(Guid id)
        {
            var group = await _uow.GroupStore.FindAsync(id);
            var groupDetail = group.ToNewEntity<Group, GroupDetail>();

            var conversation = await _uow.GroupConversationStore.FindAsync(x => x.GroupId == id);

            if (conversation != null) 
            {
                groupDetail.ConversationId = conversation.Id;
            }

            var memberships = await _uow.MembershipStore.FindAllAsync(x => x.GroupId == group.Id);

            foreach (Membership m in memberships)
            {
                var user = await _uow.UserStore.FindAsync(m.UserId);
                var userItem = user.ToNewEntity<User, UserItem>();
                groupDetail.Users.Add(userItem);
            }
	
	        var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == group.Id && x.ReferenceType == PhotoReferenceType.Group);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                groupDetail.Photos.Add(photoItem);
            }
	
	        var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == group.Id && x.ReferenceType == VideoReferenceType.Group);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                groupDetail.Videos.Add(videoItem);
            }

            return groupDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<GroupItem> GetGroupListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredGroupQuery(filters);
            var filteredGroups = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<GroupItem>();
            foreach (Group group in filteredGroups)
            {
                rows.Add(new GroupItem
                {
                    Id = group.Id,
                    Name = group.Name,
                    Description = group.Description,
                    StatusName = EnumUtils.GetNameOfGroupStatus(group.Status)
                });
            }

            return new DefaultSearchResults<GroupItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Group> GetFilteredGroupQuery(Dictionary<string, string> filters)
        {
            IQueryable<Group> groupQuery = _uow.GroupStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        groupQuery = _uow.GroupStore.FilterQuery(groupQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        groupQuery = _uow.GroupStore.FilterQuery(groupQuery, x => x.Status == (GroupStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return groupQuery;

        }
    }
}
