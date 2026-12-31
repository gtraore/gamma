using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Gamma.Business.Contracts;
using Gamma.Business.Models.Requests;
using Gamma.Data.Entities;
using Gamma.Fondation.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Gamma.Service.WebApiHost.Controllers
{
    /// <summary>
    /// Représente le contrôleur des opérations du module Gamma.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize(AuthenticationSchemes =
    JwtBearerDefaults.AuthenticationScheme)]
    [Authorize(Roles = "Employee")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Communication")]
    public class CommunicationController : Microsoft.AspNetCore.Mvc.Controller
    {
        private ICommunicationManager _communicationManager;
        private ITemplateManager _templateManager;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CommunicationController"/>.
        /// </summary>
        /// <param name="communicationManager">Le gestionnaire des Gamma.</param>
        /// <param name="templateManager">Le gestionnaire des template.</param>
        public CommunicationController(ICommunicationManager communicationManager, ITemplateManager templateManager)
        {
            _communicationManager = communicationManager;
            _templateManager = templateManager;
        }

        /// <summary>
        /// Obtient la liste des communications.
        /// </summary>
        /// <returns>La liste des communications.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Data.Entities.Communication>), 200)]
        public async Task<ActionResult<List<Data.Entities.Communication>>> GetCommunications()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunications being awakened to process request...");
            try
            {
                var communications = await _communicationManager.GetCommunicationListAsync();
                return Ok(communications);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunications->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Obtient la liste des templates.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des templates.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(DefaultSearchResults<Template>), 200)]
        public async Task<ActionResult<DefaultSearchResults<Template>>> GetTemplateListPage([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetTemplateListPage being awakened to process request...");
            try
            {
                var templates = _templateManager.GetTemplateListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(templates);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetTemplateListPage->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Obtient la liste des templates.
        /// </summary>
        /// <returns>La liste des templates.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Template>), 200)]
        public async Task<ActionResult<List<Template>>> GetCustomTemplates()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCustomTemplates being awakened to process request...");
            try
            {
                var templates = await _templateManager.GetCustomTemplateListAsync();
                return Ok(templates);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCustomTemplates->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Obtient une Gamma.
        /// </summary>
        /// <param name="id">L'id de la communication voulue.</param>
        /// <returns>La communication voulue.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Data.Entities.Communication), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Data.Entities.Communication>> GetCommunication(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunication being awakened to process request...");
            try
            {
                var communication = await _communicationManager.FindAsync(id);

                if (communication == null)
                {
                    return NotFound();
                }

                return Ok(communication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Obtient une template.
        /// </summary>
        /// <param name="id">L'id du template voulu.</param>
        /// <returns>La template voulu.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Template), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Template>> GetTemplate(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetTemplate being awakened to process request...");
            try
            {
                var template = await _templateManager.GetAsync(id);

                if (template == null)
                {
                    return NotFound();
                }

                return Ok(template);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetTemplate->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Modifie une Gamma.
        /// </summary>
        /// <param name="id">L'id de la communication à modifier.</param>
        /// <param name="communication">La communication à modifier.</param>
        /// <returns>La communication modifiée.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Data.Entities.Communication), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<IActionResult> UpdateCommunication(Guid id, [FromBody] Data.Entities.Communication communication)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateCommunication being awakened to process request...");
            try
            {
                if (id != communication.Id)
                {
                    return BadRequest();
                }

                communication = await _communicationManager.UpdateAsync(communication);

                return Ok(communication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateCommunication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Modifie un template.
        /// </summary>
        /// <param name="id">L'id du template à modifier.</param>
        /// <param name="template">Le template à modifier.</param>
        /// <returns>Le template modifié.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Template), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] Template template)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateTemplate being awakened to process request...");
            try
            {
                if (id != template.Id)
                {
                    return BadRequest();
                }

                template = await _templateManager.UpdateAsync(template);

                return Ok(template);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateTemplate->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Crée une communication.
        /// </summary>
        /// <param name="communication">La communication à créer.</param>
        /// <returns>La communication créé.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Communication), 200)]
        public async Task<ActionResult<Communication>> CreateCommunication([FromBody] Communication communication)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateCommunication being awakened to process request...");
            try
            {
                await _communicationManager.CreateAsync(communication, SendCommunicationMode.All, new Dictionary<string, string>());
                return Ok(communication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateCommunication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Crée une Gamma.
        /// </summary>
        /// <param name="communication">La communication à créer.</param>
        /// <returns>La communication créé.</returns>
        [HttpPost("{templateCode}")]
        [ProducesResponseType(typeof(Communication), 200)]
        public async Task<ActionResult<Communication>> SendManyCommunications([FromBody] SendManyCommunicationsRequest request, string templateCode)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.SendManyCommunications being awakened to process request...");
            try
            {

                if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var senderId))
                {
                    return NotFound();
                }

                if (templateCode == "new")
                {
                    string newCode = "Personnalise" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff");

                    if (request.Mode == SendCommunicationMode.All || request.Mode == SendCommunicationMode.Email)
                    {
                        if (request.NewEmailTemplate == null)
                        {
                            return BadRequest();
                        }

                        request.NewEmailTemplate.Code = newCode;

                        var template = await _templateManager.AddAsync(request.NewEmailTemplate);

                        templateCode = newCode;
                    }

                    if (request.Mode == SendCommunicationMode.All || request.Mode == SendCommunicationMode.SMS)
                    {
                        if (request.NewSMSTemplate == null)
                        {
                            return BadRequest();
                        }

                        request.NewSMSTemplate.Code = newCode;

                        var template = await _templateManager.AddAsync(request.NewSMSTemplate);

                        templateCode = newCode;
                    }
                }

                await _communicationManager.CreateManyAsync(senderId, templateCode, request.Mode, request.UserIds, request.SaveTemplate);
                return Ok();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.SendManyCommunications->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Crée un template.
        /// </summary>
        /// <param name="template">Le template à créer.</param>
        /// <returns>Le template créé.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Template), 200)]
        public async Task<ActionResult<Template>> CreateTemplate([FromBody] Template template)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateTemplate being awakened to process request...");
            try
            {
                template = await _templateManager.AddAsync(template);
                return Ok(template);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateTemplate->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Supprime une Gamma.
        /// </summary>
        /// <param name="id">L'id de la communication à supprimer.</param>
        /// <returns>La communication supprimée.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(Data.Entities.Communication), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Data.Entities.Communication>> DeleteCommunication(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCommunication being awakened to process request...");
            try
            {
                var communication = await _communicationManager.FindAsync(id);

                if (communication == null)
                {
                    return NotFound();
                }

                communication = await _communicationManager.DeleteAsync(id);
                return Ok(communication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCommunication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Supprime un template.
        /// </summary>
        /// <param name="id">L'id du template à supprimer.</param>
        /// <returns>Le template supprimé.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(Template), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Template>> DeleteTemplate(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteTemplate being awakened to process request...");
            try
            {
                var template = await _templateManager.GetAsync(id);

                if (template == null)
                {
                    return NotFound();
                }

                template = await _templateManager.DeleteAsync(id);
                return Ok(template);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteTemplate->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
