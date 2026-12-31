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
    public class CountryManager : ICountryManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CountryManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CountryManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CountryManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<CountryDetail> CreateAsync(CountryDetail entity)
        {
            var country = entity.ToNewEntity<CountryDetail, Country>();
            country = await _uow.CountryStore.CreateAsync(country);
            var countryDetail = country.ToDetail<Country, CountryDetail>();
			
            return countryDetail;
        }

        /// <inheritdoc/>
        public async Task<CountryDetail> UpdateAsync(CountryDetail entity)
        {
            var country = await _uow.CountryStore.FindAsync(x => x.Id == entity.Id);

            country.Name = entity.Name;
            country.Guidline = entity.Guidline;
            country.Status = entity.Status;

            await _uow.CountryStore.UpdateAsync(country);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Country> DeleteAsync(Guid id)
        {
            var country = await _uow.CountryStore.FindAsync(x => x.Id == id);
            country.Status = CountryStatus.Deleted;
            country = await _uow.CountryStore.UpdateAsync(country);
            return country;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Country, bool>> whereExpression)
        {
            return await _uow.CountryStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<CountryDetail> FindAsync(Guid id)
        {
            var country = await _uow.CountryStore.FindAsync(id);
            var countryDetail = country.ToNewEntity<Country, CountryDetail>();

            var citizenships = await _uow.CitizenshipStore.FindAllAsync(x => x.CountryId == country.Id);

            foreach (Citizenship c in citizenships)
            {
                var citizen = await _uow.CitizenStore.FindAsync(c.CitizenId);
                var citizenItem = citizen.ToNewEntity<Citizen, CitizenItem>();
                countryDetail.Citizens.Add(citizenItem);
            }
	
            return countryDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CountryItem> GetCountryListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCountryQuery(filters);
            var filteredCountrys = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CountryItem>();
            foreach (Country country in filteredCountrys)
            {
                rows.Add(new CountryItem
                {
                    Id = country.Id,
                    Name = country.Name,
                    Guidline = country.Guidline,
                    StatusName = EnumUtils.GetNameOfCountryStatus(country.Status)
                });
            }

            return new DefaultSearchResults<CountryItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Country> GetFilteredCountryQuery(Dictionary<string, string> filters)
        {
            IQueryable<Country> countryQuery = _uow.CountryStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        countryQuery = _uow.CountryStore.FilterQuery(countryQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        countryQuery = _uow.CountryStore.FilterQuery(countryQuery, x => x.Status == (CountryStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return countryQuery;

        }
    }
}
