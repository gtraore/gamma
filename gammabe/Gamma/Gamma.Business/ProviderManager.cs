using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Exceptions;
using Gamma.Business.Models.Requests;
using Gamma.Business.Models.DTO;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class ProviderManager : IProviderManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ProviderManager));

        private readonly Data.Contracts.IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ProviderManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ProviderManager(Data.Contracts.IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> CreateAsync(ProviderDetail entity, string password)
        {
            if (await AccountUtils.AccountExists(entity.Email, entity.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var user = entity.ToNewEntity<ProviderDetail, User>();
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            user = await _uow.UserStore.CreateAsync(user);

            var provider = entity.ToNewEntity<ProviderDetail, Provider>();
            provider.UserId = user.Id;
            provider = await _uow.ProviderStore.CreateAsync(provider);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = entity.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var providerDetail = provider.ToDetail<Provider, ProviderDetail>();
            providerDetail = providerDetail.PatchEntity(user);

            return providerDetail;
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> UpdateAsync(ProviderDetail entity)
        {
            var provider = await _uow.ProviderStore.FindIncludeAsync<Provider>("User", x => x.Id == entity.Id, x => x);
            provider.User.FirstName = entity.UserFirstName;
            provider.User.Name = entity.UserName;
            provider.User.Email = entity.Email;
            provider.User.Phone = entity.Phone;
            provider.User.Status = entity.Status;

            provider.Name = entity.Name;
            provider.PhotoPath = entity.PhotoPath;
            provider.Address = entity.Address;
            provider.Coordinate = entity.Coordinate;

            await _uow.ProviderStore.UpdateAsync(provider);
            await _uow.UserStore.UpdateAsync(provider.User);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var provider = await _uow.ProviderStore.FindAsync(id);

            provider.PhotoPath = fileLink;
            await _uow.ProviderStore.UpdateAsync(provider);

            return await FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Provider> DeleteAsync(Guid id)
        {
            var provider = await _uow.ProviderStore.FindIncludeAsync<Provider>("User", x => x.Id == id, x => x);
            provider.User.Status = UserStatus.Deleted;
            await _uow.UserStore.UpdateAsync(provider.User);
            return provider;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Provider, bool>> whereExpression)
        {
            return await _uow.ProviderStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> FindAsync(Guid id)
        {
            var provider = await _uow.ProviderStore.FindIncludeAsync<Provider>("User", x => x.Id == id || x.UserId == id, x => x);

            var providerDetail = provider.ToNewEntity<Provider, ProviderDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == provider.Id && x.ReferenceType == PhotoReferenceType.Provider);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                providerDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == provider.Id && x.ReferenceType == VideoReferenceType.Provider);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                providerDetail.Videos.Add(videoItem);
            }

            var commands = await _uow.CommandStore.FindAllAsync(x => x.ProviderId == provider.Id);

            foreach (Command c in commands)
            {
                var commandItem = c.ToNewEntity<Command, CommandItem>();
                providerDetail.ProvidedCommands.Add(commandItem);
            }

            var dishes = await _uow.DishStore.FindAllAsync(x => x.ProviderId == provider.Id);

            foreach (Dish d in dishes)
            {
                var dishItem = d.ToNewEntity<Dish, DishItem>();
                providerDetail.ProvidedDishes.Add(dishItem);
            }

            var products = await _uow.ProductStore.FindAllAsync(x => x.ProviderId == provider.Id);

            foreach (Product p in products)
            {
                var productItem = p.ToNewEntity<Product, ProductItem>();
                providerDetail.ProvidedProducts.Add(productItem);
            }

            var tools = await _uow.ToolStore.FindAllAsync(x => x.ProviderId == provider.Id);

            foreach (Tool t in tools)
            {
                var toolItem = t.ToNewEntity<Tool, ToolItem>();
                providerDetail.ProvidedTools.Add(toolItem);
            }

            return providerDetail;
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> FindAsync(Expression<Func<Provider, bool>> whereExpression)
        {
            var provider = await _uow.ProviderStore.FindAsync(whereExpression);

            if (provider != null)
            {
                return await FindAsync(provider.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ProviderItem> GetProviderListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredProviderQuery(filters);
            var filteredProviders = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<ProviderItem>();
            foreach (Provider provider in filteredProviders)
            {
                rows.Add(new ProviderItem
                {
                    Id = provider.Id,
                    UserId = provider.UserId,
                    Name = provider.Name,
                    UserName = provider.User.Name,
                    UserFirstName = provider.User.FirstName,
                    Email = provider.User.Email,
                    Phone = provider.User.Phone,
                    PhotoPath = provider.PhotoPath,
                    PositiveCount = provider.PositiveCount,
                    NegativeCount = provider.NegativeCount,
                    StatusName = EnumUtils.GetNameOfUserStatus(provider.User.Status)
                });
            }

            return new DefaultSearchResults<ProviderItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public async Task<ProviderDetail> RegisterAsync(RegisterProviderRequest registerProviderInfo)
        {
            if (await AccountUtils.AccountExists(registerProviderInfo.Provider.User.Email, registerProviderInfo.Provider.User.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var provider = registerProviderInfo.Provider;
            var user = provider.User;
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(registerProviderInfo.Password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            provider.User.Type = UserType.Provider;
            user = await _uow.UserStore.CreateAsync(user);

            provider.UserId = user.Id;
            provider = await _uow.ProviderStore.CreateAsync(provider);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = provider.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var providerDetail = provider.ToDetail<Provider, ProviderDetail>();
            providerDetail = providerDetail.PatchEntity(user);

            return providerDetail;
        }

        private IQueryable<Provider> GetFilteredProviderQuery(Dictionary<string, string> filters)
        {
            IQueryable<Provider> providerQuery = _uow.ProviderStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "phone":
                        providerQuery = _uow.ProviderStore.FilterQuery(providerQuery, x => x.User.Phone.StartsWith(filters[key]));
                        break;

                    case "email":
                        providerQuery = _uow.ProviderStore.FilterQuery(providerQuery, x => x.User.Email.StartsWith(filters[key]));
                        break;

                    case "firstName":
                        providerQuery = _uow.ProviderStore.FilterQuery(providerQuery, x => x.User.FirstName.StartsWith(filters[key]));
                        break;

                    case "name":
                        providerQuery = _uow.ProviderStore.FilterQuery(providerQuery, x => x.User.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        providerQuery = _uow.ProviderStore.FilterQuery(providerQuery, x => x.User.Status == (UserStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return providerQuery;
        }
    }
}
