using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Business.Models.Requests;
using Gamma.Business.Models.DTO;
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
    /// Représente le contrôleur des opérations du module identité.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //[AllowAnonymous]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Identity")]
    public class IdentityController : Controller
    {
        private const string connectedRole = "Employee,Delivrer,Provider,Person";
        private const string employeeDelivrerRole = "Employee,Delivrer";
        private const string employeeProviderRole = "Employee,Provider";
        private const string employeePersonRole = "Employee,Person";
        private const string employeeRole = "Employee";
        private const string delivrerRole = "Delivrer";
        private const string providerRole = "Provider";
        private const string personRole = "Person";

        private IUserManager _userManager;
        private IAuthenticationManager _authenticationManager;
        private ICommunicationManager _communicationManager;
        private IEmployeeManager _employeeManager;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="IdentityController"/>.
        /// </summary>
        /// <param name="userManager">Le gestionnaire des utilistateurs.</param>
        /// <param name="dataAccessManager">Le gestionnaire des accès aux données.</param>
        public IdentityController(ICommunicationManager communicationManager, IUserManager userManager, IAuthenticationManager authenticationManager, IEmployeeManager employeeManager)
        {
            _userManager = userManager;
            _authenticationManager = authenticationManager;
            _communicationManager = communicationManager;
            _employeeManager = employeeManager;
        }

        /// <summary>
        /// Connecte un utilisateur.
        /// </summary>
        /// <param name="loginInfo">Les informations de connexion.</param>
        /// <returns>Le résultat de la connexion.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(AuthenticationResponse), 200)]
        [ProducesResponseType(typeof(void), 400)]
        [ProducesResponseType(typeof(void), 401)]
        [AllowAnonymous]
        public async Task<AuthenticationResponse> Login([FromBody] LoginRequest loginInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.Login being awakened to process request...");

            try
            {
                User user = await _authenticationManager.ValidateLogin(loginInfo.Identifier, loginInfo.Password, UserType.Person);
                if (user == null) { return null; }

                TokenInfo token = await _authenticationManager.GenerateToken(loginInfo.Identifier);
                var referenceId = await _authenticationManager.GetReferenceId(user);
                return new AuthenticationResponse(user, token.Token, token.ExpirationTime, referenceId);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.Login->Exception: {e.GetType()}, {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Connecte un employé.
        /// </summary>
        /// <param name="loginInfo">Les informations de connexion.</param>
        /// <returns>Le résultat de la connexion.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(AuthenticationResponse), 200)]
        [ProducesResponseType(typeof(void), 400)]
        [ProducesResponseType(typeof(void), 401)]
        [AllowAnonymous]
        public async Task<AuthenticationResponse> LoginEmployee([FromBody] LoginRequest loginInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.LoginEmployee being awakened to process request...");
            try
            {
                User user = await _authenticationManager.ValidateLogin(loginInfo.Identifier, loginInfo.Password, UserType.Employee);
                if (user == null) { return null; }

                TokenInfo token = await _authenticationManager.GenerateToken(loginInfo.Identifier);
                var referenceId = await _authenticationManager.GetReferenceId(user);
                return new AuthenticationResponse(user, token.Token, token.ExpirationTime, referenceId);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.LoginEmployee->Exception: {e.GetType()}, {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Met à jour le mot de passe de l'utilisateur.
        /// </summary>
        /// <param name="updatePasswordInfo">Les informations requises pour mettre à jour le mot de passe.</param>
        /// <returns>L'utilisateur qui a fait la requête.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(User), 200)]
        [Authorize(Roles = connectedRole)]
        public async Task<ActionResult<User>> UpdatePassword([FromBody] UpdatePasswordRequest updatePasswordInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdatePassword being awakened to process request...");
            try
            {
                User user = await _authenticationManager.ValidateLogin(updatePasswordInfo.Identifier, updatePasswordInfo.Password);

                #region User Validation
                if (user == null)
                {
                    return BadRequest("Password or identifier is invalid.");
                }
                else if (User.GetIdentityUserId() != user.Id)
                {
                    return BadRequest("It is forbidden to update the password of another account.");
                }
                #endregion

                var updatedUser = await _userManager.UpdatePassword(user, updatePasswordInfo.NewPassword);

                Dictionary<string, string> messageParams = new Dictionary<string, string>();
                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = user.Id,
                    ReceiverUserId = user.Id,
                    TemplateCode = "NotificationPasswordUpdate"
                }, SendCommunicationMode.All, messageParams);

                return updatedUser;
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdatePassword->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Réinitialise le mot de passe de l'utilisateur.
        /// </summary>
        /// <param name="identifier">L'identifiant du compte à réinitialiser.</param>
        [HttpPost("{identifier}")]
        [ProducesResponseType(typeof(bool), 200)]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> ResetPassword(string identifier)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.ResetPassword being awakened to process request...");
            try
            {
                User user = await _userManager.FindAsync(x => (x.Email != null && x.Email == identifier) || (x.Phone != null && x.Phone == identifier));

                if (user == null)
                {
                    return BadRequest("Aucun compte correspondant n'a été trouvé");
                }
                var newPassword = PasswordUtils.GenerateTemporaryPassword();

                if (await _userManager.UpdatePassword(user, newPassword) == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.nouveaumotdepasse}"] = newPassword
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = user.Id,
                    ReceiverUserId = user.Id,
                    TemplateCode = "RecuperationMDPClient"
                }, SendCommunicationMode.All, messageParams);

                return Ok(true);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.ResetPassword->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Réinitialise le mot de passe de l'employee.
        /// </summary>
        /// <param name="identifier">L'identifiant du compte à réinitialiser.</param>
        [HttpPost("{employeeId}")]
        [ProducesResponseType(typeof(bool), 200)]
        [Authorize(Roles = employeeRole)]
        public async Task<ActionResult<bool>> ResetEmployeePassword(Guid employeeId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.ResetEmployeePassword being awakened to process request...");
            try
            {
                Employee employee = await _employeeManager.FindAsync(employeeId);
                if (employee == null)
                {
                    return BadRequest("Aucun compte correspondant n'a été trouvé");
                }
                User user = await _userManager.FindAsync(x => x.Id == employee.Id);

                var newPassword = PasswordUtils.GenerateTemporaryPassword();

                if (await _userManager.UpdatePassword(user, newPassword) == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.nouveaumotdepasse}"] = newPassword
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = user.Id,
                    ReceiverUserId = user.Id,
                    TemplateCode = "RecuperationMDPEmploye"
                }, SendCommunicationMode.All, messageParams);

                return Ok(true);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.ResetEmployeePassword->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée un utilistateur.
        /// </summary>
        /// <param name="user">L'utilistateur à créer.</param>
        /// <returns>L'utilistateur créé.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(User), 200)]
        [AllowAnonymous]
        public async Task<ActionResult<User>> CreateUser([FromBody] User user)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateUser being awakened to process request...");
            try
            {
                user = await _userManager.CreateAsync(user, user.PasswordHash);
                return Ok(user);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un utilistateur.
        /// </summary>
        /// <param name="id">L'id de l'utilistateur voulu.</param>
        /// <returns>L'utilistateur voulu.</returns>
        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(typeof(void), 404)]
        [Authorize(Roles = connectedRole)]
        public async Task<ActionResult<User>> GetUser(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetUser being awakened to process request...");
            try
            {
                var user = await _userManager.FindAsync(id);

                if (user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }


        /// <summary>
        /// Modifie un utilistateur.
        /// </summary>
        /// <param name="id">L'id de l'utilistateur à modifier.</param>
        /// <param name="user">L'utilistateur à modifier.</param>
        /// <returns>L'utilistateur modifié.</returns>
        [HttpPost("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(typeof(void), 400)]
        [Authorize(Roles = connectedRole)]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] User user)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateUser being awakened to process request...");
            try
            {
                if (id != user.Id)
                {
                    return BadRequest();
                }

                user = await _userManager.UpdateAsync(user);

                return Ok(user);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un utilistateur.
        /// </summary>
        /// <param name="id">L'id de l'utilistateur à supprimer.</param>
        /// <returns>L'utilistateur supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(typeof(void), 404)]
        [Authorize(Roles = connectedRole)]
        public async Task<ActionResult<User>> DeleteUser(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteUser being awakened to process request...");
            try
            {
                var user = await _userManager.FindAsync(id);

                if (user == null)
                {
                    return NotFound();
                }

                user = await _userManager.DeleteAsync(id);
                return Ok(user);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }
    }
}
