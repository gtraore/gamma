using Gamma.Data.Entities;
using Gamma.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Requests;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IEmployeeManager.
    /// </summary>
    public interface IEmployeeManager
    {
        /// <summary>
        /// Crée un employé.
        /// </summary>
        /// <param name="employee">L'employé.</param>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>L'employé créé.</returns>
        Task<Employee> CreateAsync(Employee employee, string password);

        /// <summary>
        /// Modifie un employé.
        /// </summary>
        /// <param name="employee">L'employé.</param>
        /// <returns>L'employé modifié.</returns>
        Task<Employee> UpdateAsync(Employee employee);

        /// <summary>
        /// Supprime un employé.
        /// </summary>
        /// <param name="employeeId">L'Id de l'employé.</param>
        /// <returns>L'employé supprimé.</returns>
        Task<Employee> DeleteAsync(Guid employeeId);

        /// <summary>
        /// Vérifie l'existance d'un employé.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Employee, bool>> whereExpression);

        /// <summary>
        /// Obtient un employé.
        /// </summary>
        /// <param name="id">L'Id de l'employé.</param>
        /// <returns>L'employé voulu.</returns>
        Task<Employee> FindAsync(Guid id);

        /// <summary>
        /// Obtient un employé.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'employé voulu.</returns>
        Task<Employee> FindAsync(Expression<Func<Employee, bool>> whereExpression);

        /// <summary>
        /// Obtient la liste des employés.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des employés.</returns>
        DefaultSearchResults<Employee> GetEmployeeListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Enregistre un employé.
        /// </summary>
        /// <param name="registerEmployeeInfo">Les informations d'enregistrement.</param>
        /// <returns>L'employé enregistré.</returns>
        Task<Employee> RegisterAsync(RegisterEmployeeRequest registerEmployeeInfo);
    }
}
