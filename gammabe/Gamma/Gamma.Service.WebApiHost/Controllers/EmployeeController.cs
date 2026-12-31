using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Gamma.Business.Contracts;
using Gamma.Business.Models.Exceptions;
using Gamma.Business.Models.Requests;
using Gamma.Business.Helpers;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using Gamma.Fondation.Logging;
using Gamma.Service.WebApiHost.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthorizeAttribute = Microsoft.AspNetCore.Authorization.AuthorizeAttribute;

namespace Gamma.Service.WebApiHost.Controllers
{
    /// <summary>
    /// Représente le contrôleur des opérations du module Employee.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Employee")]
    public class EmployeeController : Controller
    {
        private const string connectedRole = "Employee,Delivrer,Provider,Person";
        private const string employeeDelivrerRole = "Employee,Delivrer";
        private const string employeeProviderRole = "Employee,Provider";
        private const string employeePersonRole = "Employee,Person";
        private const string employeeRole = "Employee";
        private const string delivrerRole = "Delivrer";
        private const string providerRole = "Provider";
        private const string personRole = "Person";

        private IEmployeeManager _employeeManager;
        private ICommunicationManager _communicationManager;
        private IConfigurationRoot _config;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="EmployeeController"/>.
        /// </summary>
        /// <param name="employeeManager">Le gestionnaire des employeurs.</param>
        /// <param name="communicationManager">Le gestionnaire des communications.</param>
        /// <param name="configuration">La configuration de l'application.</param>
        public EmployeeController(IEmployeeManager employeeManager, ICommunicationManager communicationManager, 
            IConfigurationRoot configuration)
        {
            _employeeManager = employeeManager;
            _communicationManager = communicationManager;

            _config = configuration;
        }

        #region Employee

        /// <summary>
        /// Enregistre un employé.
        /// </summary>
        /// <param name="registerEmployeeInfo">L'employé à créer.</param>
        /// <returns>L'employé créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<Employee>> RegisterEmployee([FromBody] RegisterEmployeeRequest registerEmployeeInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RegisterEmployee being awakened to process request...");
            try
            {
                var employee = await _employeeManager.RegisterAsync(registerEmployeeInfo);

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = employee.UserId,
                    ReceiverUserId = employee.UserId,
                    TemplateCode = "CreationCompteEmploye"
                }, SendCommunicationMode.All, new Dictionary<string, string>());

                return Ok(employee);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.RegisterEmployee->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RegisterEmployee->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée un employé.
        /// </summary>
        /// <param name="employee">L'employé à créer.</param>
        /// <returns>L'employé créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateEmployee being awakened to process request...");
            try
            {
                string newPassword = PasswordUtils.GenerateTemporaryPassword();

                employee = await _employeeManager.CreateAsync(employee, newPassword);

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.motdepasse}"] = newPassword,
                    ["{data.identifiant}"] = employee.User.Email ?? employee.User.Phone
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = employee.UserId,
                    ReceiverUserId = employee.UserId,
                    TemplateCode = "CreationCompteEmployeSysteme"
                }, SendCommunicationMode.All, messageParams);

                return Ok(employee);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateEmployee->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateEmployee->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un employé.
        /// </summary>
        /// <param name="employee">L'employé à modifier.</param>
        /// <returns>L'employé modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<Employee>> UpdateEmployee([FromBody] Employee employee)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateEmployee being awakened to process request...");
            try
            {
                #region identityAuthorization
                var authEmployee = await _employeeManager.FindAsync(employee.UserId);
                if (!User.ValidateIdentityAuthorisation(authEmployee.UserId)) return Unauthorized();
                #endregion

                employee = await _employeeManager.UpdateAsync(employee);
                return Ok(employee);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateEmployee->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un employé.
        /// </summary>
        /// <param name="employeeId">L'id de l'employé.</param>
        /// <returns>L'employé voulu.</returns>
        [HttpGet("{employeeId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Employee>> GetEmployee(Guid employeeId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetEmployee being awakened to process request...");
            try
            {
                var employee = await _employeeManager.FindAsync(employeeId);

                if (employee == null)
                {
                    return NotFound();
                }

                #region identityAuthorization
                var authEmployee = await _employeeManager.FindAsync(employee.UserId);
                if (!User.ValidateIdentityAuthorisation(authEmployee.UserId)) return Unauthorized();
                #endregion

                return Ok(employee);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetEmployee->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des employés.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des employés.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<Employee>), 200)]
        public async Task<ActionResult<DefaultSearchResults<Employee>>> GetEmployeeList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetEmployeeList being awakened to process request...");
            try
            {
                var employeeList = _employeeManager.GetEmployeeListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(employeeList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetEmployeeList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un employé.
        /// </summary>
        /// <param name="id">L'id de l'employé à supprimer.</param>
        /// <returns>L'employé supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Employee>> DeleteEmployee(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteEmployee being awakened to process request...");
            try
            {
                var employee = await _employeeManager.FindAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }

                employee = await _employeeManager.DeleteAsync(id);
                return Ok(employee);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteEmployee->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un employé.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur lié à l'employé voulu.</param>
        /// <returns>L'employé voulu.</returns>
        [HttpGet("{userId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Employee), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Employee>> GetEmployeeByUser(Guid userId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetEmployeeByUser being awakened to process request...");
            try
            {
                #region identityAuthorization
                if (!User.ValidateIdentityAuthorisation(userId)) return Unauthorized();
                #endregion

                var employee = await _employeeManager.FindAsync(userId);

                if (employee == null)
                {
                    return NotFound();
                }

                return Ok(employee);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetEmployeeByUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion
    }
}