using Gamma.Business.Contracts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business
{    
    /// <summary>
     /// Représente les services d'un espace de travail.
     /// </summary>
    public class TemplateManager : ITemplateManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(TemplateManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="TemplateManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public TemplateManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<Template> AddAsync(Template entity)
        {
            if (entity.Code == "new")
            {
                entity.Code = "Personnalise" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff");
            }
            entity.CreationTime = DateTime.UtcNow;
            entity.Status = Data.Entities.Enums.TemplateStatus.Active;
            return await _uow.TemplateStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Template> UpdateAsync(Template entity)
        {
            return await _uow.TemplateStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Template> DeleteAsync(Guid id)
        {
            return await _uow.TemplateStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Template>> GetTemplateListAsync()
        {
            return await _uow.TemplateStore.AllAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Template>> GetCustomTemplateListAsync()
        {
            var customList = await _uow.TemplateStore.FindAllAsync(t => t.Code.StartsWith("Personnalise"));

            List<Template> resultList = new List<Template>();

            resultList.Add(new Template 
            {
                Code = "new",
                Subject = "Nouveau message"
            });

            resultList.AddRange(customList);

            return resultList;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Template, bool>> whereExpression)
        {
            return await _uow.TemplateStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<Template> GetAsync(Guid id)
        {
            return await _uow.TemplateStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public DefaultSearchResults<Template> GetTemplateListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredTemplateQuery(filters);
            var filteredTemplates = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            return new DefaultSearchResults<Template>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = filteredTemplates
            };
        }

        private IQueryable<Template> GetFilteredTemplateQuery(Dictionary<string, string> filters)
        {
            IQueryable<Template> templateQuery = _uow.TemplateStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "code":
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Code.StartsWith(filters[key]));
                        break;

                    case "subject":
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Subject.StartsWith(filters[key]));
                        break;

                    case "message":
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Message.StartsWith(filters[key]));
                        break;

                    case "type":
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Type == (TemplateType)int.Parse(filters[key]));
                        break;

                    case "status":
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Status == (TemplateStatus)int.Parse(filters[key]));
                        break;

                    case "isActive":
                        TemplateStatus status = filters[key] == "1" ? TemplateStatus.Active : TemplateStatus.Inactive;
                        templateQuery = _uow.TemplateStore.FilterQuery(templateQuery, x => x.Status == status);
                        break;
                }
            }
            return templateQuery;

        }
    }
}
