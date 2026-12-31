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
    public class CitizenManager : ICitizenManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CitizenManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CitizenManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CitizenManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<CitizenDetail> CreateAsync(CitizenDetail entity)
        {
            var citizen = entity.ToNewEntity<CitizenDetail, Citizen>();
            citizen = await _uow.CitizenStore.CreateAsync(citizen);

            foreach (var country in entity.Countries)
            {
                await _uow.CitizenshipStore.CreateAsync(new Citizenship
                {
                    CountryId = country.Id,
                    UserId = citizen.UserId,
                    PersonId = citizen.PersonId,
                    CitizenId = citizen.Id,
					Status = CitizenshipStatus.Declared
                });
            }

            var citizenDetail = citizen.ToDetail<Citizen, CitizenDetail>();
			
            return citizenDetail;
        }

        /// <inheritdoc/>
        public async Task<CitizenDetail> UpdateAsync(CitizenDetail entity)
        {
            var citizen = await _uow.CitizenStore.FindAsync(x => x.Id == entity.Id);

            citizen.Status = entity.Status;

            await _uow.CitizenStore.UpdateAsync(citizen);
			
            return entity;
        }

        /// <inheritdoc/>
        public async Task<Citizen> DeleteAsync(Guid id)
        {
            var citizen = await _uow.CitizenStore.FindAsync(x => x.Id == id);
            
            citizen.Status = CitizenStatus.Deleted;

            return await _uow.CitizenStore.UpdateAsync(citizen);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Citizen, bool>> whereExpression)
        {
            return await _uow.CitizenStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<CitizenDetail> FindAsync(Guid id)
        {
            var citizen = await _uow.CitizenStore.FindAsync(id);
            var citizenDetail = citizen.ToNewEntity<Citizen, CitizenDetail>();

            var citizenships = await _uow.CitizenshipStore.FindAllAsync(x => x.CitizenId == citizen.Id);

            foreach (Citizenship c in citizenships)
            {
                var country = await _uow.CountryStore.FindAsync(c.CountryId);
                var countryItem = country.ToNewEntity<Country, CountryItem>();
                citizenDetail.Countries.Add(countryItem);
            }

            return citizenDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CitizenItem> GetCitizenListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCitizenQuery(filters);
            var filteredCitizens = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CitizenItem>();
            foreach (Citizen citizen in filteredCitizens)
            {
                rows.Add(new CitizenItem
                {
                    Id = citizen.Id,
                    UserName = AccountUtils.GetUserFullName(citizen.User),
                    StatusName = EnumUtils.GetNameOfCitizenStatus(citizen.Status)
                });
            }

            return new DefaultSearchResults<CitizenItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Citizen> GetFilteredCitizenQuery(Dictionary<string, string> filters)
        {
            IQueryable<Citizen> citizenQuery = _uow.CitizenStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        citizenQuery = _uow.CitizenStore.FilterQuery(citizenQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        citizenQuery = _uow.CitizenStore.FilterQuery(citizenQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "status":
                        citizenQuery = _uow.CitizenStore.FilterQuery(citizenQuery, x => x.Status == (CitizenStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return citizenQuery;

        }
    }
}
