using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Exceptions;
using Gamma.Business.Models.Requests;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class EmployeeManager : IEmployeeManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(EmployeeManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="EmployeeManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public EmployeeManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<Employee> CreateAsync(Employee entity, string password)
        {
            if (await AccountUtils.AccountExists(entity.User.Email, entity.User.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(password);
            entity.User.PasswordHash = passwordHashSalt.Hash;
            entity.User.PasswordSalt = passwordHashSalt.Salt;
            entity.User.Status = UserStatus.Active;
            entity.User.Type = UserType.Employee;
            entity.User.CreationTime = DateTime.UtcNow;
            return await _uow.EmployeeStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Employee> UpdateAsync(Employee entity)
        {
            if (entity.User != null)
            {
                await _uow.UserStore.UpdateAsync(entity.User);
            }

            return await _uow.EmployeeStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Employee> DeleteAsync(Guid id)
        {
            Employee employee = await _uow.EmployeeStore.DeleteAsync(id);

            if (employee.UserId != null)
            {
                await _uow.UserStore.DeleteAsync(employee.UserId);
            }

            return employee;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Employee, bool>> whereExpression)
        {
            return await _uow.EmployeeStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<Employee> FindAsync(Guid id)
        {
            var employee = await _uow.EmployeeStore.FindIncludeAsync<Employee>("User", x => x.Id == id || x.UserId == id, x => x);

            return employee;
        }

        /// <inheritdoc/>
        public async Task<Employee> FindAsync(Expression<Func<Employee, bool>> whereExpression)
        {
            var employee = await _uow.EmployeeStore.FindIncludeAsync<Employee>("User", whereExpression, x => x);

            return employee;
        }

        public DefaultSearchResults<Employee> GetEmployeeListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredEmployeeQuery(filters);
            var filteredEmployees = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            return new DefaultSearchResults<Employee>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = filteredEmployees
            };
        }

        /// <inheritdoc/>
        public async Task<Employee> RegisterAsync(RegisterEmployeeRequest registerEmployeeInfo)
        {
            if (await AccountUtils.AccountExists(registerEmployeeInfo.Employee.User.Email, registerEmployeeInfo.Employee.User.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(registerEmployeeInfo.Password);
            var employee = registerEmployeeInfo.Employee;
            employee.User.PasswordHash = passwordHashSalt.Hash;
            employee.User.PasswordSalt = passwordHashSalt.Salt;
            employee.User.Status = UserStatus.Active;
            employee.User.Type = UserType.Employee;
            employee.User.CreationTime = DateTime.UtcNow;
            employee = await _uow.EmployeeStore.CreateAsync(employee);

            // TODO: Generate and send temporary password to email.

            return employee;
        }

        private IQueryable<Employee> GetFilteredEmployeeQuery(Dictionary<string, string> filters)
        {
            IQueryable<Employee> employeeQuery = _uow.EmployeeStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "access":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.Access == (EmployeeAccess)int.Parse(filters[key]));
                        break;

                    case "phone":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.User.Phone.StartsWith(filters[key]));
                        break;

                    case "email":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.User.Email.StartsWith(filters[key]));
                        break;

                    case "firstName":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.User.FirstName.StartsWith(filters[key]));
                        break;

                    case "name":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.User.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        employeeQuery = _uow.EmployeeStore.FilterQuery(employeeQuery, x => x.User.Status == (UserStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return employeeQuery;
        }
    }
}
