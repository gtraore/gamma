using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;
using System.Linq;
using Gamma.Business.Extensions;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class MenuManager : IMenuManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(MenuManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MenuManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public MenuManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<MenuDetail> CreateAsync(MenuDetail entity)
        {
            var menu = entity.ToNewEntity<MenuDetail, Menu>();
            menu = await _uow.MenuStore.CreateAsync(menu);
            var menuDetail = menu.ToDetail<Menu, MenuDetail>();

            return menuDetail;
        }

        /// <inheritdoc/>
        public async Task<MenuDetail> UpdateAsync(MenuDetail entity)
        {
            var menu = await _uow.MenuStore.FindAsync(x => x.Id == entity.Id);

            menu.Name = entity.Name;
            menu.Description = entity.Description;
            menu.Status = entity.Status;

            await _uow.MenuStore.UpdateAsync(menu);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Menu> DeleteAsync(Guid id)
        {
            var menu = await _uow.MenuStore.FindAsync(x => x.Id == id);
            menu.Status = MenuStatus.Deleted;
            menu = await _uow.MenuStore.UpdateAsync(menu);
            return menu;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Menu, bool>> whereExpression)
        {
            return await _uow.MenuStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<MenuDetail> FindAsync(Guid id)
        {
            var menu = await _uow.MenuStore.FindAsync(id);
            var menuDetail = menu.ToNewEntity<Menu, MenuDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == menu.Id && x.ReferenceType == PhotoReferenceType.Menu);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                menuDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == menu.Id && x.ReferenceType == VideoReferenceType.Menu);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                menuDetail.Videos.Add(videoItem);
            }

            var dishes = await _uow.DishStore.FindAllAsync(x => x.MenuId == menu.Id);

            foreach (Dish d in dishes)
            {
                var dishItem = d.ToNewEntity<Dish, DishItem>();
                menuDetail.Dishes.Add(dishItem);
            }

            var comments = await _uow.MenuCommentStore.FindAllAsync(x => x.MenuId == menu.Id);

            foreach (MenuComment c in comments)
            {
                var commentItem = c.ToNewEntity<MenuComment, CommentItem>();
                menuDetail.Comments.Add(commentItem);
            }

            var reactions = await _uow.MenuReactionStore.FindAllAsync(x => x.MenuId == menu.Id);

            foreach (MenuReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<MenuReaction, ReactionItem>();
                menuDetail.Reactions.Add(reactionItem);
            }

            var shares = await _uow.MenuShareStore.FindAllAsync(x => x.MenuId == menu.Id);

            foreach (MenuShare s in shares)
            {
                var shareItem = s.ToNewEntity<MenuShare, ShareItem>();
                menuDetail.Shares.Add(shareItem);
            }

            return menuDetail;
        }

        /// <inheritdoc/>
        public async Task<MenuDetail> FindAsync(Expression<Func<Menu, bool>> whereExpression)
        {
            var menu = await _uow.MenuStore.FindAsync(whereExpression);

            if (menu != null)
            {
                return await FindAsync(menu.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<MenuItem> GetMenuListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredMenuQuery(filters);
            var filteredMenus = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<MenuItem>();
            foreach (Menu menu in filteredMenus)
            {
                rows.Add(new MenuItem
                {
                    Id = menu.Id,
                    Name = menu.Name,
                    Description = menu.Description,
                    ProviderName = menu.Provider.Name,
                    StatusName = EnumUtils.GetNameOfMenuStatus(menu.Status)
                });
            }

            return new DefaultSearchResults<MenuItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Menu> GetFilteredMenuQuery(Dictionary<string, string> filters)
        {
            IQueryable<Menu> menuQuery = _uow.MenuStore.GetQuery("Provider");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        menuQuery = _uow.MenuStore.FilterQuery(menuQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "name":
                        menuQuery = _uow.MenuStore.FilterQuery(menuQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        menuQuery = _uow.MenuStore.FilterQuery(menuQuery, x => x.Status == (MenuStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return menuQuery;
        }
    }
}
