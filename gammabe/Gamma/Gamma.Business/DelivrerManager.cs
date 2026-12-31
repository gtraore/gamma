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
    public class DelivrerManager : IDelivrerManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(DelivrerManager));

        private readonly Data.Contracts.IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="DelivrerManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public DelivrerManager(Data.Contracts.IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<DelivrerDetail> CreateAsync(DelivrerDetail entity, string password)
        {
            if (await AccountUtils.AccountExists(entity.Email, entity.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var user = entity.ToNewEntity<DelivrerDetail, User>();
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            user = await _uow.UserStore.CreateAsync(user);

            var delivrer = entity.ToNewEntity<DelivrerDetail, Delivrer>();
            delivrer.UserId = user.Id;
            delivrer = await _uow.DelivrerStore.CreateAsync(delivrer);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = entity.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var delivrerDetail = delivrer.ToDetail<Delivrer, DelivrerDetail>();
            delivrerDetail = delivrerDetail.PatchEntity(user);

            return delivrerDetail;
        }

        /// <inheritdoc/>
        public async Task<DelivrerDetail> UpdateAsync(DelivrerDetail entity)
        {
            var delivrer = await _uow.DelivrerStore.FindIncludeAsync<Delivrer>("User", x => x.Id == entity.Id, x => x);
            delivrer.User.FirstName = entity.FirstName;
            delivrer.User.Name = entity.Name;
            delivrer.User.Email = entity.Email;
            delivrer.User.Phone = entity.Phone;
            delivrer.User.Status = entity.Status;

            delivrer.Type = entity.Type;
            delivrer.BirthDate = entity.BirthDate;
            delivrer.Civility = entity.Civility;
            delivrer.RateCurrency = entity.RateCurrency;
            delivrer.RateCurrency = entity.RateCurrency;
            delivrer.RateValue = entity.RateValue;

            await _uow.DelivrerStore.UpdateAsync(delivrer);
            await _uow.UserStore.UpdateAsync(delivrer.User);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Delivrer> DeleteAsync(Guid id)
        {
            var delivrer = await _uow.DelivrerStore.FindIncludeAsync<Delivrer>("User", x => x.Id == id, x => x);
            delivrer.User.Status = UserStatus.Deleted;
            await _uow.UserStore.UpdateAsync(delivrer.User);
            return delivrer;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Delivrer, bool>> whereExpression)
        {
            return await _uow.DelivrerStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<DelivrerDetail> FindAsync(Guid id)
        {
            var delivrer = await _uow.DelivrerStore.FindIncludeAsync<Delivrer>("User", x => x.Id == id || x.UserId == id, x => x);
            var delivrerDetail = delivrer.ToNewEntity<Delivrer, DelivrerDetail>();

            var commands = await _uow.CommandStore.FindAllAsync(x => x.DelivrerId == delivrer.Id);

            foreach (Command c in commands)
            {
                var commandItem = c.ToNewEntity<Command, CommandItem>();
                delivrerDetail.DeliveredCommands.Add(commandItem);
            }

            return delivrerDetail;
        }

        /// <inheritdoc/>
        public async Task<DelivrerDetail> FindAsync(Expression<Func<Delivrer, bool>> whereExpression)
        {
            var delivrer = await _uow.DelivrerStore.FindAsync(whereExpression);

            if (delivrer != null)
            {
                return await FindAsync(delivrer.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<DelivrerItem> GetDelivrerListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredDelivrerQuery(filters);
            var filteredDelivrers = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<DelivrerItem>();
            foreach (Delivrer delivrer in filteredDelivrers)
            {
                rows.Add(new DelivrerItem
                {
                    Id = delivrer.Id,
                    UserId = delivrer.UserId,
                    Name = delivrer.User.Name,
                    FirstName = delivrer.User.FirstName,
                    Email = delivrer.User.Email,
                    Phone = delivrer.User.Phone,
                    BirthDate = delivrer.BirthDate,
                    Civility = delivrer.Civility,
                    NegativeCount = delivrer.NegativeCount,
                    PositiveCount = delivrer.PositiveCount,
                    TypeName = EnumUtils.GetNameOfDelivrerType(delivrer.Type),
                    StatusName = EnumUtils.GetNameOfUserStatus(delivrer.User.Status)
                });
            }

            return new DefaultSearchResults<DelivrerItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public async Task<DelivrerDetail> RegisterAsync(RegisterDelivrerRequest registerDelivrerInfo)
        {
            if (await AccountUtils.AccountExists(registerDelivrerInfo.Delivrer.User.Email, registerDelivrerInfo.Delivrer.User.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var delivrer = registerDelivrerInfo.Delivrer;
            var user = delivrer.User;
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(registerDelivrerInfo.Password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            delivrer.User.Type = UserType.Delivrer;
            user = await _uow.UserStore.CreateAsync(user);

            delivrer.UserId = user.Id;
            delivrer = await _uow.DelivrerStore.CreateAsync(delivrer);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = delivrer.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var delivrerDetail = delivrer.ToDetail<Delivrer, DelivrerDetail>();
            delivrerDetail = delivrerDetail.PatchEntity(user);

            return delivrerDetail;
        }

        private IQueryable<Delivrer> GetFilteredDelivrerQuery(Dictionary<string, string> filters)
        {
            IQueryable<Delivrer> delivrerQuery = _uow.DelivrerStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "phone":
                        delivrerQuery = _uow.DelivrerStore.FilterQuery(delivrerQuery, x => x.User.Phone.StartsWith(filters[key]));
                        break;

                    case "email":
                        delivrerQuery = _uow.DelivrerStore.FilterQuery(delivrerQuery, x => x.User.Email.StartsWith(filters[key]));
                        break;

                    case "firstName":
                        delivrerQuery = _uow.DelivrerStore.FilterQuery(delivrerQuery, x => x.User.FirstName.StartsWith(filters[key]));
                        break;

                    case "name":
                        delivrerQuery = _uow.DelivrerStore.FilterQuery(delivrerQuery, x => x.User.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        delivrerQuery = _uow.DelivrerStore.FilterQuery(delivrerQuery, x => x.User.Status == (UserStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return delivrerQuery;
        }
    }
}
