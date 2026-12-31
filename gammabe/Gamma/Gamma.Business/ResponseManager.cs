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
    public class ResponseManager : IResponseManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ResponseManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ResponseManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ResponseManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ResponseDetail> CreateAsync(ResponseDetail entity)
        {
			ResponseDetail responseDetail = null;

			if(entity.Type == InteractionReferenceType.Contract && entity.ContractCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, ContractResponse>();
				response = await _uow.ContractResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<ContractResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Revision && entity.RevisionCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, RevisionResponse>();
				response = await _uow.RevisionResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<RevisionResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Event && entity.EventCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, EventResponse>();
				response = await _uow.EventResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<EventResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Menu && entity.MenuCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, MenuResponse>();
				response = await _uow.MenuResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<MenuResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Dish && entity.DishCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, DishResponse>();
				response = await _uow.DishResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<DishResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Product && entity.ProductCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, ProductResponse>();
				response = await _uow.ProductResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<ProductResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Tool && entity.ToolCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, ToolResponse>();
				response = await _uow.ToolResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<ToolResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Promotion && entity.PromotionCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, PromotionResponse>();
				response = await _uow.PromotionResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<PromotionResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.UserPublication && entity.UserPublicationCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, UserPublicationResponse>();
				response = await _uow.UserPublicationResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<UserPublicationResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, CommunityPublicationResponse>();
				response = await _uow.CommunityPublicationResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<CommunityPublicationResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Photo && entity.PhotoCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, PhotoResponse>();
				response = await _uow.PhotoResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<PhotoResponse, ResponseDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Video && entity.VideoCommentId.HasValue)
			{
				var response = entity.ToNewEntity<ResponseDetail, VideoResponse>();
				response = await _uow.VideoResponseStore.CreateAsync(response);
				responseDetail = response.ToDetail<VideoResponse, ResponseDetail>();
			}

			return responseDetail;
        }

        /// <inheritdoc/>
        public async Task<ResponseDetail> UpdateAsync(ResponseDetail entity)
        {
			if(entity.Type == InteractionReferenceType.Contract && entity.ContractCommentId.HasValue)
			{
				var response = await _uow.ContractResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.ContractResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Revision && entity.RevisionCommentId.HasValue)
			{
				var response = await _uow.RevisionResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.RevisionResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Event && entity.EventCommentId.HasValue)
			{
				var response = await _uow.EventResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.EventResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Menu && entity.MenuCommentId.HasValue)
			{
				var response = await _uow.MenuResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.MenuResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Dish && entity.DishCommentId.HasValue)
			{
				var response = await _uow.DishResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.DishResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Product && entity.ProductCommentId.HasValue)
			{
				var response = await _uow.ProductResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.ProductResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Tool && entity.ToolCommentId.HasValue)
			{
				var response = await _uow.ToolResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.ToolResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Promotion && entity.PromotionCommentId.HasValue)
			{
				var response = await _uow.PromotionResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.PromotionResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.UserPublication && entity.UserPublicationCommentId.HasValue)
			{
				var response = await _uow.UserPublicationResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.UserPublicationResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationCommentId.HasValue)
			{
				var response = await _uow.CommunityPublicationResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.CommunityPublicationResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Photo && entity.PhotoCommentId.HasValue)
			{
				var response = await _uow.PhotoResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.PhotoResponseStore.UpdateAsync(response);
			}
			else if(entity.Type == InteractionReferenceType.Video && entity.VideoCommentId.HasValue)
			{
				var response = await _uow.VideoResponseStore.FindAsync(x => x.Id == entity.Id);
				response.Content = entity.Content;
				response.Status = entity.Status;
				await _uow.VideoResponseStore.UpdateAsync(response);
			}

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type)
        {
			if(type == InteractionReferenceType.Contract)
			{
				var response = await _uow.ContractResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.ContractResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var response = await _uow.RevisionResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.RevisionResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Event)
			{
				var response = await _uow.EventResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.EventResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var response = await _uow.MenuResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.MenuResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var response = await _uow.DishResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.DishResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Product)
			{
				var response = await _uow.ProductResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.ProductResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var response = await _uow.ToolResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.ToolResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var response = await _uow.PromotionResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.PromotionResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var response = await _uow.UserPublicationResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.UserPublicationResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var response = await _uow.CommunityPublicationResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.CommunityPublicationResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var response = await _uow.PhotoResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.PhotoResponseStore.UpdateAsync(response);
			}
			else if(type == InteractionReferenceType.Video)
			{
				var response = await _uow.VideoResponseStore.FindAsync(x => x.Id == id);
				response.Status = ResponseStatus.Deleted;
				response = await _uow.VideoResponseStore.UpdateAsync(response);
			}

            return id;
        }

        /// <inheritdoc/>
        public async Task<ResponseDetail> FindAsync(Guid id, InteractionReferenceType type)
        {
			ResponseDetail responseDetail = null;
			
			if(type == InteractionReferenceType.Contract)
			{
				var response = await _uow.ContractResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<ContractResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var response = await _uow.RevisionResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<RevisionResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var response = await _uow.EventResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<EventResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var response = await _uow.MenuResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<MenuResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var response = await _uow.DishResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<DishResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var response = await _uow.ProductResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<ProductResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var response = await _uow.ToolResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<ToolResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var response = await _uow.PromotionResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<PromotionResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var response = await _uow.UserPublicationResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<UserPublicationResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var response = await _uow.CommunityPublicationResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<CommunityPublicationResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var response = await _uow.PhotoResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<PhotoResponse, ResponseDetail>();
			}
			else if(type == InteractionReferenceType.Video)
			{
				var response = await _uow.VideoResponseStore.FindAsync(id);
				responseDetail = response.ToNewEntity<VideoResponse, ResponseDetail>();
			}

            return responseDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ResponseItem> GetResponseListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type)
        {
            var rows = new List<ResponseItem>();
			int count = 0;
			
			if(type == InteractionReferenceType.Contract)
			{
				var request = _uow.ContractResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var request = _uow.RevisionResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var request = _uow.EventResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var request = _uow.MenuResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var request = _uow.DishResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var request = _uow.ProductResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var request = _uow.ToolResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var request = _uow.PromotionResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var request = _uow.UserPublicationResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var request = _uow.CommunityPublicationResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var request = _uow.PhotoResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Video)
			{
				var request = _uow.VideoResponseStore.GetQuery("User");
				var responses = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var response in responses)
				{
					rows.Add(new ResponseItem
					{
						Id = response.Id,
						Content = response.Content,
						UserName = AccountUtils.GetUserFullName(response.User),
						StatusName = EnumUtils.GetNameOfResponseStatus(response.Status)
					});
				}
				count = request.Count();
			}

            return new DefaultSearchResults<ResponseItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = count,
                Results = rows
            };
        }
    }
}
