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
using System.Linq;
using System.Threading.Tasks;
using AuthorizeAttribute = Microsoft.AspNetCore.Authorization.AuthorizeAttribute;
using Gamma.Business.Models.DTO;

namespace Gamma.Service.WebApiHost.Controllers
{
    /// <summary>
    /// Représente le contrôleur des opérations du module Administration.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Administration")]
    public class AdministrationController : Controller
    {
        private const string connectedRole = "Employee,Delivrer,Provider,Person";
        private const string employeeDelivrerRole = "Employee,Delivrer";
        private const string employeeProviderRole = "Employee,Provider";
        private const string employeePersonRole = "Employee,Person";
        private const string employeeRole = "Employee";
        private const string delivrerRole = "Delivrer";
        private const string providerRole = "Provider";
        private const string personRole = "Person";

        private IParticipationManager _participationManager;
        private IEventManager _eventManager;
        private IVoteManager _voteManager;
        private IRevisionManager _revisionManager;
        private IContractManager _contractManager;
        private INeedProcessManager _needProcessManager;
        private INeedLevelManager _needLevelManager;
        private IContractLevelManager _contractLevelManager;
        private ICitizenManager _citizenManager;
        private ICountryManager _countryManager;
        private IConfigurationRoot _config;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="AdministrationController"/>.
        /// </summary>
        /// <param name="participationManager">Le gestionnaire des participations.</param>
        /// <param name="eventManager">Le gestionnaire des événements.</param>
        /// <param name="voteManager">Le gestionnaire des votes.</param>
        /// <param name="revisionManager">Le gestionnaire des révisions.</param>
        /// <param name="contractManager">Le gestionnaire des contrats.</param>
        /// <param name="needProcessManager">Le gestionnaire des groupes d'activités.</param>
        /// <param name="needLevelManager">Le gestionnaire des niveuax de besoin.</param>
        /// <param name="contractLevelManager">Le gestionnaire des hiérarchies des normes.</param>
        /// <param name="citizenManager">Le gestionnaire des citoyens.</param>
        /// <param name="countryManager">Le gestionnaire des pays.</param>
        /// <param name="configuration">La configuration de l'application.</param>
        public AdministrationController(IPublicationManager publicationManager, IParticipationManager participationManager,
            IEventManager eventManager, IVoteManager voteManager, IRevisionManager revisionManager,
            IContractManager contractManager, INeedProcessManager needProcessManager, INeedLevelManager needLevelManager,
            IContractLevelManager contractLevelManager, ICitizenManager citizenManager, ICountryManager countryManager,
            IConfigurationRoot configuration)
        {
            _participationManager = participationManager;
            _eventManager = eventManager;
            _voteManager = voteManager;
            _revisionManager = revisionManager;
            _contractManager = contractManager;
            _needProcessManager = needProcessManager;
            _needLevelManager = needLevelManager;
            _contractLevelManager = contractLevelManager;
            _citizenManager = citizenManager;
            _countryManager = countryManager;

            _config = configuration;
        }

        #region Country

        /// <summary>
        /// Crée un pays.
        /// </summary>
        /// <param name="country">Le pays à créer.</param>
        /// <returns>Le pays créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CountryDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<CountryDetail>> CreateCountry([FromBody] CountryDetail country)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateCountry being awakened to process request...");
            try
            {
                country = await _countryManager.CreateAsync(country);
                return Ok(country);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateCountry->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateCountry->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un pays.
        /// </summary>
        /// <param name="country">Le pays à modifier.</param>
        /// <returns>Le pays modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CountryDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CountryDetail>> UpdateCountry([FromBody] CountryDetail country)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateCountry being awakened to process request...");
            try
            {
                country = await _countryManager.UpdateAsync(country);
                return Ok(country);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateCountry->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un pays.
        /// </summary>
        /// <param name="countryId">L'id du pays.</param>
        /// <returns>Le pays voulu.</returns>
        [HttpGet("{countryId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CountryDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<CountryDetail>> GetCountry(Guid countryId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCountry being awakened to process request...");
            try
            {
                var country = await _countryManager.FindAsync(countryId);

                if (country == null)
                {
                    return NotFound();
                }

                return Ok(country);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCountry->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des pays.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des pays.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CountryItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CountryItem>>> GetCountryList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCountryList being awakened to process request...");
            try
            {
                var countryList = _countryManager.GetCountryListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(countryList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCountryList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un pays.
        /// </summary>
        /// <param name="id">L'id du pays à supprimer.</param>
        /// <returns>Le pays supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Country), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Country>> DeleteCountry(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCountry being awakened to process request...");
            try
            {
                var country = await _countryManager.FindAsync(id);

                if (country == null)
                {
                    return NotFound();
                }

                var result = await _countryManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCountry->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Citizen

        /// <summary>
        /// Crée un citoyen.
        /// </summary>
        /// <param name="citizen">Le citoyen à créer.</param>
        /// <returns>Le citoyen créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CitizenDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<CitizenDetail>> CreateCitizen([FromBody] CitizenDetail citizen)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateCitizen being awakened to process request...");
            try
            {
                citizen = await _citizenManager.CreateAsync(citizen);
                return Ok(citizen);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateCitizen->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateCitizen->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un citoyen.
        /// </summary>
        /// <param name="citizen">Le citoyen à modifier.</param>
        /// <returns>Le citoyen modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CitizenDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CitizenDetail>> UpdateCitizen([FromBody] CitizenDetail citizen)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateCitizen being awakened to process request...");
            try
            {
                citizen = await _citizenManager.UpdateAsync(citizen);
                return Ok(citizen);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateCitizen->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un citoyen.
        /// </summary>
        /// <param name="citizenId">L'id du citoyen.</param>
        /// <returns>Le citoyen voulu.</returns>
        [HttpGet("{citizenId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CitizenDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<CitizenDetail>> GetCitizen(Guid citizenId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCitizen being awakened to process request...");
            try
            {
                var citizen = await _citizenManager.FindAsync(citizenId);

                if (citizen == null)
                {
                    return NotFound();
                }

                return Ok(citizen);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCitizen->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des citoyens.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des citoyens.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CitizenItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CitizenItem>>> GetCitizenList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCitizenList being awakened to process request...");
            try
            {
                var citizenList = _citizenManager.GetCitizenListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(citizenList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCitizenList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un citoyen.
        /// </summary>
        /// <param name="id">L'id du citoyen à supprimer.</param>
        /// <returns>Le citoyen supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Citizen), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Citizen>> DeleteCitizen(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCitizen being awakened to process request...");
            try
            {
                var citizen = await _citizenManager.FindAsync(id);

                if (citizen == null)
                {
                    return NotFound();
                }

                var result = await _citizenManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCitizen->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region ContractLevel

        /// <summary>
        /// Crée une hiérarchie de norme.
        /// </summary>
        /// <param name="contractLevel">La hiérarchie de norme à créer.</param>
        /// <returns>La hiérarchie de norme créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ContractLevelDetail>> CreateContractLevel([FromBody] ContractLevelDetail contractLevel)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateContractLevel being awakened to process request...");
            try
            {
                contractLevel = await _contractLevelManager.CreateAsync(contractLevel);
                return Ok(contractLevel);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateContractLevel->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateContractLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une hiérarchie de norme.
        /// </summary>
        /// <param name="contractLevel">La hiérarchie de norme à modifier.</param>
        /// <returns>La hiérarchie de norme modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ContractLevelDetail>> UpdateContractLevel([FromBody] ContractLevelDetail contractLevel)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateContractLevel being awakened to process request...");
            try
            {
                contractLevel = await _contractLevelManager.UpdateAsync(contractLevel);
                return Ok(contractLevel);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateContractLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une hiérarchie de norme.
        /// </summary>
        /// <param name="contractLevelId">L'id de la hiérarchie de norme.</param>
        /// <returns>La hiérarchie de norme voulue.</returns>
        [HttpGet("{contractLevelId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ContractLevelDetail>> GetContractLevel(Guid contractLevelId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetContractLevel being awakened to process request...");
            try
            {
                var contractLevel = await _contractLevelManager.FindAsync(contractLevelId);

                if (contractLevel == null)
                {
                    return NotFound();
                }

                return Ok(contractLevel);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetContractLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des hiérarchies de norme.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des hiérarchies de norme.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ContractLevelItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ContractLevelItem>>> GetContractLevelList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetContractLevelList being awakened to process request...");
            try
            {
                var contractLevelList = _contractLevelManager.GetContractLevelListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(contractLevelList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetContractLevelList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une hiérarchie de norme.
        /// </summary>
        /// <param name="id">L'id de la hiérarchie de norme à supprimer.</param>
        /// <returns>La hiérarchie de norme supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractLevel), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ContractLevel>> DeleteContractLevel(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteContractLevel being awakened to process request...");
            try
            {
                var contractLevel = await _contractLevelManager.FindAsync(id);

                if (contractLevel == null)
                {
                    return NotFound();
                }

                var result = await _contractLevelManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteContractLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region NeedLevel

        /// <summary>
        /// Crée un niveau de besoin.
        /// </summary>
        /// <param name="needLevel">Le niveau de besoin à créer.</param>
        /// <returns>Le niveau de besoin créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<NeedLevelDetail>> CreateNeedLevel([FromBody] NeedLevelDetail needLevel)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateNeedLevel being awakened to process request...");
            try
            {
                needLevel = await _needLevelManager.CreateAsync(needLevel);
                return Ok(needLevel);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateNeedLevel->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateNeedLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un niveau de besoin.
        /// </summary>
        /// <param name="needLevel">Le niveau de besoin à modifier.</param>
        /// <returns>Le niveau de besoin modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<NeedLevelDetail>> UpdateNeedLevel([FromBody] NeedLevelDetail needLevel)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateNeedLevel being awakened to process request...");
            try
            {
                needLevel = await _needLevelManager.UpdateAsync(needLevel);
                return Ok(needLevel);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateNeedLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un niveau de besoin.
        /// </summary>
        /// <param name="needLevelId">L'id du niveau de besoin.</param>
        /// <returns>Le niveau de besoin voulu.</returns>
        [HttpGet("{needLevelId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedLevelDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<NeedLevelDetail>> GetNeedLevel(Guid needLevelId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetNeedLevel being awakened to process request...");
            try
            {
                var needLevel = await _needLevelManager.FindAsync(needLevelId);

                if (needLevel == null)
                {
                    return NotFound();
                }

                return Ok(needLevel);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetNeedLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des niveaux de besoin.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des niveaux de besoin.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<NeedLevelItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<NeedLevelItem>>> GetNeedLevelList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetNeedLevelList being awakened to process request...");
            try
            {
                var needLevelList = _needLevelManager.GetNeedLevelListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(needLevelList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetNeedLevelList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un niveau de besoin.
        /// </summary>
        /// <param name="id">L'id du niveau de besoin à supprimer.</param>
        /// <returns>Le niveau de besoin supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedLevel), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<NeedLevel>> DeleteNeedLevel(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteNeedLevel being awakened to process request...");
            try
            {
                var needLevel = await _needLevelManager.FindAsync(id);

                if (needLevel == null)
                {
                    return NotFound();
                }

                var result = await _needLevelManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteNeedLevel->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region NeedProcess

        /// <summary>
        /// Crée un groupe d'activité.
        /// </summary>
        /// <param name="needProcess">Le groupe d'activité à créer.</param>
        /// <returns>Le groupe d'activité créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedProcessDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<NeedProcessDetail>> CreateNeedProcess([FromBody] NeedProcessDetail needProcess)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateNeedProcess being awakened to process request...");
            try
            {
                needProcess = await _needProcessManager.CreateAsync(needProcess);
                return Ok(needProcess);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateNeedProcess->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateNeedProcess->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un groupe d'activité.
        /// </summary>
        /// <param name="needProcess">Le groupe d'activité à modifier.</param>
        /// <returns>Le groupe d'activité modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedProcessDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<NeedProcessDetail>> UpdateNeedProcess([FromBody] NeedProcessDetail needProcess)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateNeedProcess being awakened to process request...");
            try
            {
                needProcess = await _needProcessManager.UpdateAsync(needProcess);
                return Ok(needProcess);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateNeedProcess->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un groupe d'activité.
        /// </summary>
        /// <param name="needProcessId">L'id du groupe d'activité.</param>
        /// <returns>Le groupe d'activité voulu.</returns>
        [HttpGet("{needProcessId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedProcessDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<NeedProcessDetail>> GetNeedProcess(Guid needProcessId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetNeedProcess being awakened to process request...");
            try
            {
                var needProcess = await _needProcessManager.FindAsync(needProcessId);

                if (needProcess == null)
                {
                    return NotFound();
                }

                return Ok(needProcess);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetNeedProcess->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des groupes d'activité.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des groupes d'activité.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<NeedProcessItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<NeedProcessItem>>> GetNeedProcessList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetNeedProcessList being awakened to process request...");
            try
            {
                var needProcessList = _needProcessManager.GetNeedProcessListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(needProcessList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetNeedProcessList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un groupe d'activité.
        /// </summary>
        /// <param name="id">L'id du groupe d'activité à supprimer.</param>
        /// <returns>Le groupe d'activité supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(NeedProcess), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<NeedProcess>> DeleteNeedProcess(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteNeedProcess being awakened to process request...");
            try
            {
                var needProcess = await _needProcessManager.FindAsync(id);

                if (needProcess == null)
                {
                    return NotFound();
                }

                var result = await _needProcessManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteNeedProcess->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Contract

        /// <summary>
        /// Crée un contrat.
        /// </summary>
        /// <param name="contract">Le contrat à créer.</param>
        /// <returns>Le contrat créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ContractDetail>> CreateContract([FromBody] ContractDetail contract)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateContract being awakened to process request...");
            try
            {
                contract = await _contractManager.CreateAsync(contract);
                return Ok(contract);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateContract->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateContract->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un contrat.
        /// </summary>
        /// <param name="contract">Le contrat à modifier.</param>
        /// <returns>Le contrat modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ContractDetail>> UpdateContract([FromBody] ContractDetail contract)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateContract being awakened to process request...");
            try
            {
                contract = await _contractManager.UpdateAsync(contract);
                return Ok(contract);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateContract->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un contrat.
        /// </summary>
        /// <param name="contractId">L'id du contrat.</param>
        /// <returns>Le contrat voulu.</returns>
        [HttpGet("{contractId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ContractDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ContractDetail>> GetContract(Guid contractId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetContract being awakened to process request...");
            try
            {
                var contract = await _contractManager.FindAsync(contractId);

                if (contract == null)
                {
                    return NotFound();
                }

                return Ok(contract);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetContract->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des contrats.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des contrats.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ContractItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ContractItem>>> GetContractList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetContractList being awakened to process request...");
            try
            {
                var contractList = _contractManager.GetContractListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(contractList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetContractList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un contrat.
        /// </summary>
        /// <param name="id">L'id du contrat à supprimer.</param>
        /// <returns>Le contrat supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Contract), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Contract>> DeleteContract(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteContract being awakened to process request...");
            try
            {
                var contract = await _contractManager.FindAsync(id);

                if (contract == null)
                {
                    return NotFound();
                }

                var result = await _contractManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteContract->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Revision

        /// <summary>
        /// Crée une révision.
        /// </summary>
        /// <param name="revision">La révision à créer.</param>
        /// <returns>La révision créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(RevisionDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<RevisionDetail>> CreateRevision([FromBody] RevisionDetail revision)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateRevision being awakened to process request...");
            try
            {
                revision = await _revisionManager.CreateAsync(revision);
                return Ok(revision);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateRevision->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateRevision->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une révision.
        /// </summary>
        /// <param name="revision">La révision à modifier.</param>
        /// <returns>La révision modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(RevisionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<RevisionDetail>> UpdateRevision([FromBody] RevisionDetail revision)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateRevision being awakened to process request...");
            try
            {
                revision = await _revisionManager.UpdateAsync(revision);
                return Ok(revision);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateRevision->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une révision.
        /// </summary>
        /// <param name="revisionId">L'id de la révision.</param>
        /// <returns>La révision voulue.</returns>
        [HttpGet("{revisionId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(RevisionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<RevisionDetail>> GetRevision(Guid revisionId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetRevision being awakened to process request...");
            try
            {
                var revision = await _revisionManager.FindAsync(revisionId);

                if (revision == null)
                {
                    return NotFound();
                }

                return Ok(revision);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetRevision->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des révisions.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des révisions.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<RevisionItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<RevisionItem>>> GetRevisionList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetRevisionList being awakened to process request...");
            try
            {
                var revisionList = _revisionManager.GetRevisionListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(revisionList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetRevisionList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une révision.
        /// </summary>
        /// <param name="id">L'id de la révision à supprimer.</param>
        /// <returns>La révision supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Revision), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Revision>> DeleteRevision(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteRevision being awakened to process request...");
            try
            {
                var revision = await _revisionManager.FindAsync(id);

                if (revision == null)
                {
                    return NotFound();
                }

                var result = await _revisionManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteRevision->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Vote

        /// <summary>
        /// Crée un vote.
        /// </summary>
        /// <param name="vote">Le vote à créer.</param>
        /// <returns>Le vote créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(VoteDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<VoteDetail>> CreateVote([FromBody] VoteDetail vote)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateVote being awakened to process request...");
            try
            {
                vote = await _voteManager.CreateAsync(vote);
                return Ok(vote);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateVote->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateVote->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un vote.
        /// </summary>
        /// <param name="vote">Le vote à modifier.</param>
        /// <returns>Le vote modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(VoteDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<VoteDetail>> UpdateVote([FromBody] VoteDetail vote)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateVote being awakened to process request...");
            try
            {
                vote = await _voteManager.UpdateAsync(vote);
                return Ok(vote);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateVote->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un vote.
        /// </summary>
        /// <param name="voteId">L'id du vote.</param>
        /// <returns>Le vote voulu.</returns>
        [HttpGet("{voteId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(VoteDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<VoteDetail>> GetVote(Guid voteId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetVote being awakened to process request...");
            try
            {
                var vote = await _voteManager.FindAsync(voteId);

                if (vote == null)
                {
                    return NotFound();
                }

                return Ok(vote);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetVote->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des votes.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des votes.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<VoteItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<VoteItem>>> GetVoteList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetVoteList being awakened to process request...");
            try
            {
                var voteList = _voteManager.GetVoteListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(voteList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetVoteList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un vote.
        /// </summary>
        /// <param name="id">L'id du vote à supprimer.</param>
        /// <returns>Le vote supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Vote), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Vote>> DeleteVote(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteVote being awakened to process request...");
            try
            {
                var vote = await _voteManager.FindAsync(id);

                if (vote == null)
                {
                    return NotFound();
                }

                var result = await _voteManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteVote->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Event

        /// <summary>
        /// Crée un événement.
        /// </summary>
        /// <param name="evnt">L'événement à créer.</param>
        /// <returns>L'événement créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(EventDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<EventDetail>> CreateEvent([FromBody] EventDetail evnt)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateEvent being awakened to process request...");
            try
            {
                evnt = await _eventManager.CreateAsync(evnt);
                return Ok(evnt);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateEvent->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateEvent->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un événement.
        /// </summary>
        /// <param name="evnt">L'événement à modifier.</param>
        /// <returns>L'événement modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(EventDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<EventDetail>> UpdateEvent([FromBody] EventDetail evnt)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateEvent being awakened to process request...");
            try
            {
                evnt = await _eventManager.UpdateAsync(evnt);
                return Ok(evnt);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateEvent->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un événement.
        /// </summary>
        /// <param name="eventId">L'id de l'événement.</param>
        /// <returns>L'événement voulu.</returns>
        [HttpGet("{eventId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(EventDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<EventDetail>> GetEvent(Guid eventId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetEvent being awakened to process request...");
            try
            {
                var evnt = await _eventManager.FindAsync(eventId);

                if (evnt == null)
                {
                    return NotFound();
                }

                return Ok(evnt);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetEvent->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des événements.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des événements.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<EventItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<EventItem>>> GetEventList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetEventList being awakened to process request...");
            try
            {
                var eventList = _eventManager.GetEventListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(eventList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetEventList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un événement.
        /// </summary>
        /// <param name="id">L'id de l'événement à supprimer.</param>
        /// <returns>L'événement supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Event), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Event>> DeleteEvent(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteEvent being awakened to process request...");
            try
            {
                var evnt = await _eventManager.FindAsync(id);

                if (evnt == null)
                {
                    return NotFound();
                }

                var result = await _eventManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteEvent->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Participation

        /// <summary>
        /// Crée une participation.
        /// </summary>
        /// <param name="participation">La participation à créer.</param>
        /// <returns>La participation créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ParticipationDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ParticipationDetail>> CreateParticipation([FromBody] ParticipationDetail participation)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateParticipation being awakened to process request...");
            try
            {
                participation = await _participationManager.CreateAsync(participation);
                return Ok(participation);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateParticipation->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateParticipation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une participation.
        /// </summary>
        /// <param name="participation">La participation à modifier.</param>
        /// <returns>La participation modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ParticipationDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ParticipationDetail>> UpdateParticipation([FromBody] ParticipationDetail participation)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateParticipation being awakened to process request...");
            try
            {
                participation = await _participationManager.UpdateAsync(participation);
                return Ok(participation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateParticipation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une participation.
        /// </summary>
        /// <param name="participationId">L'id de la participation.</param>
        /// <returns>La participation voulue.</returns>
        [HttpGet("{participationId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ParticipationDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ParticipationDetail>> GetParticipation(Guid participationId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetParticipation being awakened to process request...");
            try
            {
                var participation = await _participationManager.FindAsync(participationId);

                if (participation == null)
                {
                    return NotFound();
                }

                return Ok(participation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetParticipation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des participations.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des participations.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ParticipationItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ParticipationItem>>> GetParticipationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetParticipationList being awakened to process request...");
            try
            {
                var participationList = _participationManager.GetParticipationListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(participationList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetParticipationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une participation.
        /// </summary>
        /// <param name="id">L'id de la participation à supprimer.</param>
        /// <returns>La participation supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Participation), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Participation>> DeleteParticipation(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteParticipation being awakened to process request...");
            try
            {
                var participation = await _participationManager.FindAsync(id);

                if (participation == null)
                {
                    return NotFound();
                }

                var result = await _participationManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteParticipation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion
    }
}