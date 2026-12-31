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
    public class ShareManager : IShareManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ShareManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ShareManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ShareManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ShareDetail> CreateAsync(ShareDetail entity)
        {
			ShareDetail shareDetail = null;

			var person = await _uow.PersonStore.FindAsync(x => x.UserId == entity.UserId);

			if(entity.ReferenceType == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, ContractShare>();
				share = await _uow.ContractShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<ContractShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, RevisionShare>();
				share = await _uow.RevisionShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<RevisionShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, EventShare>();
				share = await _uow.EventShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<EventShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, MenuShare>();
				share = await _uow.MenuShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<MenuShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, DishShare>();
				share = await _uow.DishShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<DishShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, ProductShare>();
				share = await _uow.ProductShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<ProductShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, ToolShare>();
				share = await _uow.ToolShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<ToolShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, PromotionShare>();
				share = await _uow.PromotionShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<PromotionShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, UserPublicationShare>();
				share = await _uow.UserPublicationShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<UserPublicationShare, ShareDetail>();
				shareDetail.PersonId = person.Id;

				await _uow.UserPublicationStore.CreateAsync(new UserPublication
				{
					UserId = entity.UserId,
					PersonId = shareDetail.PersonId.Value,
					Visibility = EnumUtils.GetPublicationVisibilityEquivalence(entity.Type),
					Content = entity.ShareContent,
					SharedPublicationId = entity.UserPublicationId
				});
			}
			else if(entity.ReferenceType == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, CommunityPublicationShare>();
				share = await _uow.CommunityPublicationShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<CommunityPublicationShare, ShareDetail>();
				shareDetail.PersonId = person.Id;

				await _uow.CommunityPublicationStore.CreateAsync(new CommunityPublication
				{
					UserId = entity.UserId,
					CommunityId = shareDetail.CommunityId.Value,
					Visibility = EnumUtils.GetPublicationVisibilityEquivalence(entity.Type),
					Content = entity.ShareContent,
					SharedPublicationId = entity.CommunityPublicationId
				});
			}
			else if(entity.ReferenceType == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, PhotoShare>();
				share = await _uow.PhotoShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<PhotoShare, ShareDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var share = entity.ToNewEntity<ShareDetail, VideoShare>();
				share = await _uow.VideoShareStore.CreateAsync(share);
				shareDetail = share.ToDetail<VideoShare, ShareDetail>();
			}

			return shareDetail;
        }

        /// <inheritdoc/>
        public async Task<ShareDetail> UpdateAsync(ShareDetail entity)
        {
			if(entity.ReferenceType == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var share = await _uow.ContractShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.ContractShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var share = await _uow.RevisionShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.RevisionShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var share = await _uow.EventShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.EventShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var share = await _uow.MenuShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.MenuShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var share = await _uow.DishShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.DishShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var share = await _uow.ProductShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.ProductShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var share = await _uow.ToolShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.ToolShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var share = await _uow.PromotionShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.PromotionShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var share = await _uow.UserPublicationShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.UserPublicationShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var share = await _uow.CommunityPublicationShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.CommunityPublicationShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var share = await _uow.PhotoShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.PhotoShareStore.UpdateAsync(share);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var share = await _uow.VideoShareStore.FindAsync(x => x.Id == entity.Id);
				share.Type = entity.Type;
				await _uow.VideoShareStore.UpdateAsync(share);
			}

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type)
        {
			if(type == InteractionReferenceType.Contract)
			{
				await _uow.ContractShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Revision)
			{
				await _uow.RevisionShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Event)
			{
				await _uow.EventShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Menu)
			{
				await _uow.MenuShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Dish)
			{
				await _uow.DishShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Product)
			{
				await _uow.ProductShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Tool)
			{
				await _uow.ToolShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				await _uow.PromotionShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				await _uow.UserPublicationShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				await _uow.CommunityPublicationShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Photo)
			{
				await _uow.PhotoShareStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Video)
			{
				await _uow.VideoShareStore.DeleteAsync(id);
			}

            return id;
        }

        /// <inheritdoc/>
        public async Task<ShareDetail> FindAsync(Guid id, InteractionReferenceType type)
        {
			ShareDetail shareDetail = null;
			
			if(type == InteractionReferenceType.Contract)
			{
				var share = await _uow.ContractShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<ContractShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var share = await _uow.RevisionShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<RevisionShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var share = await _uow.EventShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<EventShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var share = await _uow.MenuShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<MenuShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var share = await _uow.DishShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<DishShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var share = await _uow.ProductShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<ProductShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var share = await _uow.ToolShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<ToolShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var share = await _uow.PromotionShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<PromotionShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var share = await _uow.UserPublicationShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<UserPublicationShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var share = await _uow.CommunityPublicationShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<CommunityPublicationShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var share = await _uow.PhotoShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<PhotoShare, ShareDetail>();
			}
			else if(type == InteractionReferenceType.Video)
			{
				var share = await _uow.VideoShareStore.FindAsync(id);
				shareDetail = share.ToNewEntity<VideoShare, ShareDetail>();
			}

            return shareDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ShareItem> GetShareListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type)
        {
            var rows = new List<ShareItem>();
			int count = 0;
			
			if(type == InteractionReferenceType.Contract)
			{
				var request = _uow.ContractShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var request = _uow.RevisionShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var request = _uow.EventShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var request = _uow.MenuShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var request = _uow.DishShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var request = _uow.ProductShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var request = _uow.ToolShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var request = _uow.PromotionShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var request = _uow.UserPublicationShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var request = _uow.CommunityPublicationShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var request = _uow.PhotoShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Video)
			{
				var request = _uow.VideoShareStore.GetQuery("User");
				var shares = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var share in shares)
				{
					rows.Add(new ShareItem
					{
						Id = share.Id,
						UserName = AccountUtils.GetUserFullName(share.User),
						TypeName = EnumUtils.GetNameOfShareType(share.Type)
					});
				}
				count = request.Count();
			}

            return new DefaultSearchResults<ShareItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = count,
                Results = rows
            };
        }
    }
}
