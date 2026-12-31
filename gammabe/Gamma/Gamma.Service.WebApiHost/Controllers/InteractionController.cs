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
    /// Représente le contrôleur des opérations du module Interaction.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Interaction")]
    public class InteractionController : Controller
    {
        private const string connectedRole = "Employee,Delivrer,Provider,Person";
        private const string employeeDelivrerRole = "Employee,Delivrer";
        private const string employeeProviderRole = "Employee,Provider";
        private const string employeePersonRole = "Employee,Person";
        private const string employeeRole = "Employee";
        private const string delivrerRole = "Delivrer";
        private const string providerRole = "Provider";
        private const string personRole = "Person";

        private IProviderManager _providerManager;
        private IPersonManager _personManager;
        private ICommunicationManager _communicationManager;
        private IDishManager _dishManager;
        private IIngredientManager _ingredientManager;
        private IProductManager _productManager;
        private IToolManager _toolManager;
        private IPromotionManager _promotionManager;
        private IShareManager _shareManager;
        private IReactionManager _reactionManager;
        private IResponseManager _responseManager;
        private ICommentManager _commentManager;
        private IMessageManager _messageManager;
        private IVideoManager _videoManager;
        private IPhotoManager _photoManager;
        private IPublicationManager _publicationManager;
        private IGroupManager _groupManager;
        private ICommunityManager _communityManager;
        private IConfigurationRoot _config;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="InteractionController"/>.
        /// </summary>
        /// <param name="providerManager">Le gestionnaire des fournisseurs.</param>
        /// <param name="personManager">Le gestionnaire des personnes.</param>
        /// <param name="communicationManager">Le gestionnaire des communications.</param>
        /// <param name="dishManager">Le gestionnaire des plats.</param>
        /// <param name="ingredientManager">Le gestionnaire des ingrédients.</param>
        /// <param name="productManager">Le gestionnaire des produits.</param>
        /// <param name="toolManager">Le gestionnaire des outils.</param>
        /// <param name="promotionManager">Le gestionnaire des promotions.</param>
        /// <param name="shareManager">Le gestionnaire des partages.</param>
        /// <param name="reactionManager">Le gestionnaire des réactions.</param>
        /// <param name="responseManager">Le gestionnaire des réponses.</param>
        /// <param name="commentManager">Le gestionnaire des commentaires.</param>
        /// <param name="messageManager">Le gestionnaire des messages.</param>
        /// <param name="videoManager">Le gestionnaire des vidéos.</param>
        /// <param name="photoManager">Le gestionnaire des photos.</param>
        /// <param name="publicationManager">Le gestionnaire des publications.</param>
        /// <param name="groupManager">Le gestionnaire des groupes.</param>
        /// <param name="communityManager">Le gestionnaire des communautés.</param>
        /// <param name="configuration">La configuration de l'application.</param>
        public InteractionController(IProviderManager providerManager, IPersonManager personManager,
            ICommunicationManager communicationManager, IDishManager dishManager, IIngredientManager ingredientManager, 
            IProductManager productManager, IToolManager toolManager, IPromotionManager promotionManager,
            IShareManager shareManager, IReactionManager reactionManager, IResponseManager responseManager,
            ICommentManager commentManager, IMessageManager messageManager, IVideoManager videoManager,
            IPhotoManager photoManager, IPublicationManager publicationManager,
            IGroupManager groupManager, ICommunityManager communityManager, IConfigurationRoot configuration)
        {
            _providerManager = providerManager;
            _personManager = personManager;
            _communicationManager = communicationManager;
            _dishManager = dishManager;
            _ingredientManager = ingredientManager;
            _productManager = productManager;
            _toolManager = toolManager;
            _promotionManager = promotionManager;
            _shareManager = shareManager;
            _reactionManager = reactionManager;
            _responseManager = responseManager;
            _commentManager = commentManager;
            _messageManager = messageManager;
            _videoManager = videoManager;
            _photoManager = photoManager;
            _publicationManager = publicationManager;
            _groupManager = groupManager;
            _communityManager = communityManager;

            _config = configuration;
        }

        #region Group

        /// <summary>
        /// Crée un groupe.
        /// </summary>
        /// <param name="group">Le groupe à créer.</param>
        /// <returns>Le groupe créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(GroupDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<GroupDetail>> CreateGroup([FromBody] GroupDetail group)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateGroup being awakened to process request...");
            try
            {
                group = await _groupManager.CreateAsync(group, User.GetIdentityUserId());
                return Ok(group);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateGroup->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un groupe.
        /// </summary>
        /// <param name="group">Le groupe à modifier.</param>
        /// <returns>Le groupe modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(GroupDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<GroupDetail>> UpdateGroup([FromBody] GroupDetail group)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateGroup being awakened to process request...");
            try
            {
                group = await _groupManager.UpdateAsync(group);
                return Ok(group);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateGroup->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un groupe.
        /// </summary>
        /// <param name="groupId">L'id du groupe.</param>
        /// <returns>Le groupe voulu.</returns>
        [HttpGet("{groupId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(GroupDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<GroupDetail>> GetGroup(Guid groupId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetGroup being awakened to process request...");
            try
            {
                var group = await _groupManager.FindAsync(groupId);

                if (group == null)
                {
                    return NotFound();
                }

                return Ok(group);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetGroup->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des groupes.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des groupes.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<GroupItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<GroupItem>>> GetGroupList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetGroupList being awakened to process request...");
            try
            {
                var groupList = _groupManager.GetGroupListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(groupList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetGroupList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un groupe.
        /// </summary>
        /// <param name="id">L'id du groupe à supprimer.</param>
        /// <returns>Le groupe supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Group), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Group>> DeleteGroup(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteGroup being awakened to process request...");
            try
            {
                var group = await _groupManager.FindAsync(id);

                if (group == null)
                {
                    return NotFound();
                }

                var result = await _groupManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteGroup->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Community

        /// <summary>
        /// Crée une communauté.
        /// </summary>
        /// <param name="community">La communauté à créer.</param>
        /// <returns>La communauté créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<CommunityDetail>> CreateCommunity([FromBody] CommunityDetail community)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateCommunity being awakened to process request...");
            try
            {
                community = await _communityManager.CreateAsync(community, User.GetIdentityUserId());
                return Ok(community);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une communauté.
        /// </summary>
        /// <param name="community">La communauté à modifier.</param>
        /// <returns>La communauté modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CommunityDetail>> UpdateCommunity([FromBody] CommunityDetail community)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateCommunity being awakened to process request...");
            try
            {
                community = await _communityManager.UpdateAsync(community);
                return Ok(community);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une communauté.
        /// </summary>
        /// <param name="communityId">L'id de la communauté.</param>
        /// <returns>La communauté voulue.</returns>
        [HttpGet("{communityId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<CommunityDetail>> GetCommunity(Guid communityId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunity being awakened to process request...");
            try
            {
                var community = await _communityManager.FindAsync(communityId, User.GetIdentityUserId());

                if (community == null)
                {
                    return NotFound();
                }

                return Ok(community);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une communauté.
        /// </summary>
        /// <param name="id">L'id de la communauté à supprimer.</param>
        /// <returns>La communauté supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Community), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Community>> DeleteCommunity(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCommunity being awakened to process request...");
            try
            {
                var community = await _communityManager.FindAsync(id, User.GetIdentityUserId());

                if (community == null)
                {
                    return NotFound();
                }

                var result = await _communityManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des communautés pour lesquelles une invitation a été reçue.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CommunityItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CommunityItem>>> GetCommunityInvitationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunityInvitationList being awakened to process request...");
            try
            {
                var communityList = _communityManager.GetCommunityInvitationList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(communityList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunityInvitationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des communautés suggérées.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CommunityItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CommunityItem>>> GetCommunitySuggestionList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunitySuggestionList being awakened to process request...");
            try
            {
                var communityList = _communityManager.GetCommunitySuggestionList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(communityList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunitySuggestionList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des communautés joints.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des communautés.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CommunityItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CommunityItem>>> GetCommunityList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunityList being awakened to process request...");
            try
            {
                var communityList = _communityManager.GetCommunityList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(communityList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunityList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Envoie des invitations de jonction à une communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La communauté modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        public async Task<ActionResult<CommunityDetail>> SendInvitations([FromBody] CommunityInvitationRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.SendInvitations being awakened to process request...");
            try
            {
                var result = await _communityManager.SendInvitationsAsync(User.GetIdentityUserId(), request.CommunityId, request.UserIds, User.GetIdentityUserId());
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.SendInvitations->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Demande une jonction à une communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La jonction demandée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Jonction), 200)]
        public async Task<ActionResult<Jonction>> JoinCommunity([FromBody] CommunityRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.JoinCommunity being awakened to process request...");
            try
            {
                var result = await _communityManager.JoinCommunityAsync(request.Id, request.CommunityId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.JoinCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Accepte une invitation à une communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La jonction acceptée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Jonction), 200)]
        public async Task<ActionResult<Jonction>> AcceptInvitation([FromBody] CommunityRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.AcceptInvitation being awakened to process request...");
            try
            {
                var result = await _communityManager.AcceptInvitationAsync(request.Id, request.CommunityId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.AcceptInvitation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Refuse une invitation à une communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La jonction rufusée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Jonction), 200)]
        public async Task<ActionResult<Jonction>> DeclineInvitation([FromBody] CommunityRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeclineInvitation being awakened to process request...");
            try
            {
                var result = await _communityManager.DeclineInvitationAsync(request.Id, request.CommunityId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeclineInvitation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Quitte une communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La communauté quittée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        public async Task<ActionResult<CommunityDetail>> QuitCommunity([FromBody] CommunityRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.QuitCommunity being awakened to process request...");
            try
            {
                var result = await _communityManager.QuitCommunityAsync(request.Id, request.CommunityId, User.GetIdentityUserId());
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.QuitCommunity->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Désactive une suggestion de communauté.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La communauté non désirée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityDetail), 200)]
        public async Task<ActionResult<CommunityDetail>> DisableSuggestion([FromBody] CommunityRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DisableSuggestion being awakened to process request...");
            try
            {
                var result = await _communityManager.DisableSuggestionAsync(request.Id, request.CommunityId, User.GetIdentityUserId());
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DisableSuggestion->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Person

        /// <summary>
        /// Enregistre une personne.
        /// </summary>
        /// <param name="registerPersonInfo">La personne à créer.</param>
        /// <returns>La personne créée.</returns>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PersonDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PersonDetail>> RegisterPerson([FromBody] RegisterPersonRequest registerPersonInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RegisterPerson being awakened to process request...");
            try
            {
                var person = await _personManager.RegisterAsync(registerPersonInfo);

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = person.UserId,
                    ReceiverUserId = person.UserId,
                    TemplateCode = "CreationComptePersonne"
                }, SendCommunicationMode.All, new Dictionary<string, string>());

                return Ok(person);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.RegisterPerson->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RegisterPerson->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée une personne.
        /// </summary>
        /// <param name="person">La personne à créer.</param>
        /// <returns>La personne créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(PersonDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PersonDetail>> CreatePerson([FromBody] PersonDetail person)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreatePerson being awakened to process request...");
            try
            {
                string newPassword = PasswordUtils.GenerateTemporaryPassword();

                person = await _personManager.CreateAsync(person, newPassword);

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.motdepasse}"] = newPassword,
                    ["{data.identifiant}"] = person.Email ?? person.Phone
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = person.UserId,
                    ReceiverUserId = person.UserId,
                    TemplateCode = "CreationComptePersonneSysteme"
                }, SendCommunicationMode.All, messageParams);

                return Ok(person);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreatePerson->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreatePerson->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une personne.
        /// </summary>
        /// <param name="person">La personne à modifier.</param>
        /// <returns>La personne modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PersonDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<PersonDetail>> UpdatePerson([FromBody] PersonDetail person)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdatePerson being awakened to process request...");
            try
            {
                #region identityAuthorization
                var authPerson = await _personManager.FindAsync(person.UserId, User.GetIdentityUserId());
                if (!User.ValidateIdentityAuthorisation(authPerson.UserId)) return Unauthorized();
                #endregion

                person = await _personManager.UpdateAsync(person);
                return Ok(person);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdatePerson->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une personne.
        /// </summary>
        /// <param name="personId">L'id de la personne.</param>
        /// <returns>La personne voulue.</returns>
        [HttpGet("{personId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PersonDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<PersonDetail>> GetPerson(Guid personId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPerson being awakened to process request...");
            try
            {
                var person = await _personManager.FindAsync(personId, User.GetIdentityUserId());

                if (person == null)
                {
                    return NotFound();
                }

                return Ok(person);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPerson->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des personnes.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PersonItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PersonItem>>> GetPersonList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPersonList being awakened to process request...");
            try
            {
                var personList = _personManager.GetPersonListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(personList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPersonList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des personnes ayant envoyé une demande.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PersonItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PersonItem>>> GetCircleRequestList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCircleRequestList being awakened to process request...");
            try
            {
                var personList = _personManager.GetCircleRequestList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(personList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCircleRequestList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des personnes suggérées.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PersonItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PersonItem>>> GetCircleSuggestionList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCircleSuggestionList being awakened to process request...");
            try
            {
                var personList = _personManager.GetCircleSuggestionList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(personList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCircleSuggestionList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des personnes liées.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PersonItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PersonItem>>> GetNetworkList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetNetworkList being awakened to process request...");
            try
            {
                var personList = _personManager.GetNetworkList(User.GetIdentityUserId(), searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(personList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetNetworkList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une personne.
        /// </summary>
        /// <param name="id">L'id de la personne à supprimer.</param>
        /// <returns>La personne supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Person), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Person>> DeletePerson(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeletePerson being awakened to process request...");
            try
            {
                var person = await _personManager.FindAsync(id, User.GetIdentityUserId());

                if (person == null)
                {
                    return NotFound();
                }

                var result = await _personManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeletePerson->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une personne.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur lié à la personne voulue.</param>
        /// <returns>La personne voulue.</returns>
        [HttpGet("{userId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PersonDetail), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<PersonDetail>> GetPersonByUser(Guid userId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPersonByUser being awakened to process request...");
            try
            {
                #region identityAuthorization
                if (!User.ValidateIdentityAuthorisation(userId)) return Unauthorized();
                #endregion

                var person = await _personManager.FindAsync(userId, User.GetIdentityUserId());

                if (person == null)
                {
                    return NotFound();
                }

                return Ok(person);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPersonByUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Demande un lien entre personnes.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le lien demandé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Circle), 200)]
        public async Task<ActionResult<Circle>> RequestCircle([FromBody] CircleRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RequestCircle being awakened to process request...");
            try
            {
                var result = await _personManager.RequestCircleAsync(request.Id, request.LinkedId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RequestCircle->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Confirme un lien entre personnes.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le lien confirmé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Circle), 200)]
        public async Task<ActionResult<Circle>> ConfirmCircle([FromBody] CircleRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.ConfirmCircle being awakened to process request...");
            try
            {
                var result = await _personManager.ConfirmCircleAsync(request.Id, request.LinkedId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.ConfirmCircle->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Annule un lien entre personnes.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le lien annulé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Circle), 200)]
        public async Task<ActionResult<Circle>> CancelCircle([FromBody] CircleRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CancelCircle being awakened to process request...");
            try
            {
                var result = await _personManager.CancelCircleAsync(request.Id, request.LinkedId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CancelCircle->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un lien entre personnes.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le lien supprimé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Circle), 200)]
        public async Task<ActionResult<Circle>> DeleteCircle([FromBody] CircleRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCircle being awakened to process request...");
            try
            {
                var result = await _personManager.DeleteCircleAsync(request.Id, request.LinkedId);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCircle->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Message

        /// <summary>
        /// Recherche une conversation de groupe.
        /// </summary>
        /// <param name="groupId">L'id du groupe.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(GroupConversation), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<GroupConversation>> SearchGroupConversation([FromBody] List<Guid> userIds)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.SearchGroupConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.SearchGroupConversationAsync(userIds, User.GetIdentityUserId());
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.SearchGroupConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Recherche une conversation entre personne.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PersonConversation), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<PersonConversation>> SearchPersonConversation([FromBody] Guid userId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.SearchPersonConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.SearchPersonConversationAsync(userId, User.GetIdentityUserId());
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.SearchPersonConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Recherche une conversation.
        /// </summary>
        /// <param name="communityId">L'id de la communauté.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommunityConversation), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CommunityConversation>> SearchCommunityConversation([FromBody] Guid communityId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.SearchCommunityConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.SearchCommunityConversationAsync(communityId, User.GetIdentityUserId());
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.SearchCommunityConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée un message.
        /// </summary>
        /// <param name="message">Le message à créer.</param>
        /// <returns>Le message créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(MessageItem), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<MessageItem>> CreateMessage([FromBody] MessageDetail message)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateMessage being awakened to process request...");
            try
            {
                var messageItem = await _messageManager.CreateAsync(message);
                return Ok(messageItem);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateMessage->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un message.
        /// </summary>
        /// <param name="message">Le message à modifier.</param>
        /// <returns>Le message modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(MessageDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<MessageDetail>> UpdateMessage([FromBody] MessageDetail message)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateMessage being awakened to process request...");
            try
            {
                message = await _messageManager.UpdateAsync(message);
                return Ok(message);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateMessage->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un message.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le message voulu.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(MessageDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<MessageDetail>> GetMessage([FromBody] MessageRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMessage being awakened to process request...");
            try
            {
                var message = await _messageManager.FindAsync(request.Id, request.Type);

                if (message == null)
                {
                    return NotFound();
                }

                return Ok(message);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMessage->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ConversationItem), 200)]
        public async Task<ActionResult<ConversationItem>> GetGroupConversation(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetGroupConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.GetGroupConversationAsync(id);
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetGroupConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ConversationItem), 200)]
        public async Task<ActionResult<ConversationItem>> GetPersonConversation(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPersonConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.GetPersonConversationAsync(id, User.GetIdentityUserId());
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPersonConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une conversation.
        /// </summary>
        /// <param name="id">L'Id de la conversation.</param>
        /// <returns>La conversation voulue.</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ConversationItem), 200)]
        public async Task<ActionResult<ConversationItem>> GetCommunityConversation(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunityConversation being awakened to process request...");
            try
            {
                var conversation = await _messageManager.GetCommunityConversationAsync(id);
                return Ok(conversation);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunityConversation->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des messages.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ConversationItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ConversationItem>>> GetGroupConversationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetGroupConversationList being awakened to process request...");
            try
            {
                var conversationList = _messageManager.GetGroupConversationListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, User.GetIdentityUserId());
                return Ok(conversationList);
            }
            catch (MissingParameterException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.GetGroupConversationList->MissingParameterException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetGroupConversationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des messages.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ConversationItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ConversationItem>>> GetPersonConversationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPersonConversationList being awakened to process request...");
            try
            {
                var conversationList = _messageManager.GetPersonConversationListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, User.GetIdentityUserId());
                return Ok(conversationList);
            }
            catch (MissingParameterException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.GetPersonConversationList->MissingParameterException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPersonConversationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des messages.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ConversationItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ConversationItem>>> GetCommunityConversationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommunityConversationList being awakened to process request...");
            try
            {
                var conversationList = _messageManager.GetCommunityConversationListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, User.GetIdentityUserId());
                return Ok(conversationList);
            }
            catch (MissingParameterException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.GetCommunityConversationList->MissingParameterException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommunityConversationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des messages.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des messages.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<MessageItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<MessageItem>>> GetMessageList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMessageList being awakened to process request...");
            try
            {
                var messageList = _messageManager.GetMessageListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.MessageType, User.GetIdentityUserId());
                return Ok(messageList);
            }
            catch (MissingParameterException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.GetMessageList->MissingParameterException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMessageList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un message.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le message supprimé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeleteMessage([FromBody] MessageRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteMessage being awakened to process request...");
            try
            {
                var message = await _messageManager.FindAsync(request.Id, request.Type);

                if (message == null)
                {
                    return NotFound();
                }

                await _messageManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteMessage->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Publication

        /// <summary>
        /// Crée une publication.
        /// </summary>
        /// <param name="publication">La publication à créer.</param>
        /// <returns>La publication créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PublicationDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PublicationDetail>> CreatePublication([FromBody] PublicationDetail publication)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreatePublication being awakened to process request...");
            try
            {
                publication = await _publicationManager.CreateAsync(publication);
                return Ok(publication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreatePublication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une publication.
        /// </summary>
        /// <param name="publication">La publication à modifier.</param>
        /// <returns>La publication modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PublicationDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<PublicationDetail>> UpdatePublication([FromBody] PublicationDetail publication)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdatePublication being awakened to process request...");
            try
            {
                publication = await _publicationManager.UpdateAsync(publication);
                return Ok(publication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdatePublication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une publication.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La publication voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PublicationDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<PublicationDetail>> GetPublication([FromBody] PublicationRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPublication being awakened to process request...");
            try
            {
                var publication = await _publicationManager.FindAsync(request.Id, request.Type, User.GetIdentityUserId());

                if (publication == null)
                {
                    return NotFound();
                }

                return Ok(publication);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPublication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des publications.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des publications.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PublicationItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PublicationItem>>> GetPublicationList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPublicationList being awakened to process request...");
            try
            {
                var publicationList = _publicationManager.GetPublicationListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.PublicationType, User.GetIdentityUserId());
                return Ok(publicationList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPublicationList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une publication.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La publication supprimée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeletePublication([FromBody] PublicationRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeletePublication being awakened to process request...");
            try
            {
                var publication = await _publicationManager.FindAsync(request.Id, request.Type, User.GetIdentityUserId());

                if (publication == null)
                {
                    return NotFound();
                }

                await _publicationManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeletePublication->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Photo

        /// <summary>
        /// Crée une photo.
        /// </summary>
        /// <param name="photo">La photo à créer.</param>
        /// <returns>La photo créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PhotoDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PhotoDetail>> CreatePhoto([FromBody] PhotoDetail photo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreatePhoto being awakened to process request...");
            try
            {
                photo = await _photoManager.CreateAsync(photo);
                return Ok(photo);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreatePhoto->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une photo.
        /// </summary>
        /// <param name="photo">La photo à modifier.</param>
        /// <returns>La photo modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PhotoDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<PhotoDetail>> UpdatePhoto([FromBody] PhotoDetail photo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdatePhoto being awakened to process request...");
            try
            {
                photo = await _photoManager.UpdateAsync(photo);
                return Ok(photo);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdatePhoto->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une photo.
        /// </summary>
        /// <param name="photoId">L'id de la photo.</param>
        /// <returns>La photo voulue.</returns>
        [HttpGet("{photoId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PhotoDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<PhotoDetail>> GetPhoto(Guid photoId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPhoto being awakened to process request...");
            try
            {
                var photo = await _photoManager.FindAsync(photoId);

                if (photo == null)
                {
                    return NotFound();
                }

                return Ok(photo);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPhoto->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des photos.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des photos.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PhotoItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PhotoItem>>> GetPhotoList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPhotoList being awakened to process request...");
            try
            {
                var photoList = _photoManager.GetPhotoListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(photoList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPhotoList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une photo.
        /// </summary>
        /// <param name="id">L'id de la photo à supprimer.</param>
        /// <returns>La photo supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Photo), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Photo>> DeletePhoto(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeletePhoto being awakened to process request...");
            try
            {
                var photo = await _photoManager.FindAsync(id);

                if (photo == null)
                {
                    return NotFound();
                }

                var result = await _photoManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeletePhoto->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<ActionResult<string>> UploadPhoto([FromForm] PhotoType type, [FromForm] IFormFile file, [FromForm] string elementId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UploadPhoto being awakened to process request...");
            try
            {
                var link = _config.GetSection("Files").GetValue<string>("PhotoLink");

                var fileLink = await DocumentHelper.UploadPhoto(file, type, link);

                switch (type)
                {
                    case PhotoType.Provider:
                        var provider = await _providerManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;

                    case PhotoType.Ingredient:
                        var ingredient = await _ingredientManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;

                    case PhotoType.Dish:
                        var dish = await _dishManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;

                    case PhotoType.Product:
                        var product = await _productManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;

                    case PhotoType.Tool:
                        var tool = await _toolManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;

                    case PhotoType.Promotion:
                        var promotion = await _promotionManager.UpdatePhotoAsync(new Guid(elementId), fileLink);
                        break;
                }

                return Ok(fileLink);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UploadPhoto->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Video

        /// <summary>
        /// Crée une vidéo.
        /// </summary>
        /// <param name="video">La vidéo à créer.</param>
        /// <returns>La vidéo créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(VideoDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<VideoDetail>> CreateVideo([FromBody] VideoDetail video)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateVideo being awakened to process request...");
            try
            {
                video = await _videoManager.CreateAsync(video);
                return Ok(video);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateVideo->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une vidéo.
        /// </summary>
        /// <param name="video">La vidéo à modifier.</param>
        /// <returns>La vidéo modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(VideoDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<VideoDetail>> UpdateVideo([FromBody] VideoDetail video)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateVideo being awakened to process request...");
            try
            {
                video = await _videoManager.UpdateAsync(video);
                return Ok(video);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateVideo->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une vidéo.
        /// </summary>
        /// <param name="videoId">L'id de la vidéo.</param>
        /// <returns>La vidéo voulue.</returns>
        [HttpGet("{videoId}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(VideoDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<VideoDetail>> GetVideo(Guid videoId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetVideo being awakened to process request...");
            try
            {
                var video = await _videoManager.FindAsync(videoId);

                if (video == null)
                {
                    return NotFound();
                }

                return Ok(video);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetVideo->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des vidéos.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des vidéos.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<VideoItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<VideoItem>>> GetVideoList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetVideoList being awakened to process request...");
            try
            {
                var videoList = _videoManager.GetVideoListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(videoList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetVideoList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une vidéo.
        /// </summary>
        /// <param name="id">L'id de la vidéo à supprimer.</param>
        /// <returns>La vidéo supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Video), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Video>> DeleteVideo(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteVideo being awakened to process request...");
            try
            {
                var video = await _videoManager.FindAsync(id);

                if (video == null)
                {
                    return NotFound();
                }

                var result = await _videoManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteVideo->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Comment

        /// <summary>
        /// Crée un commentaire.
        /// </summary>
        /// <param name="comment">Le commentaire à créer.</param>
        /// <returns>Le commentaire créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(PublicationDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PublicationDetail>> CreateComment([FromBody] CommentDetail comment)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateComment being awakened to process request...");
            try
            {
                await _commentManager.CreateAsync(comment);

                PublicationDetail publicationDetail = null;

                if (comment.Type == InteractionReferenceType.CommunityPublication && comment.CommunityPublicationId.HasValue)
                {
                    publicationDetail = await _publicationManager.FindAsync(comment.CommunityPublicationId.Value, PublicationType.Community, User.GetIdentityUserId());
                }
                else if (comment.Type == InteractionReferenceType.UserPublication && comment.UserPublicationId.HasValue)
                {
                    publicationDetail = await _publicationManager.FindAsync(comment.UserPublicationId.Value, PublicationType.Person, User.GetIdentityUserId());
                }

                return Ok(publicationDetail);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateComment->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un commentaire.
        /// </summary>
        /// <param name="comment">Le commentaire à modifier.</param>
        /// <returns>Le commentaire modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommentDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CommentDetail>> UpdateComment([FromBody] CommentDetail comment)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateComment being awakened to process request...");
            try
            {
                comment = await _commentManager.UpdateAsync(comment);
                return Ok(comment);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateComment->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un commentaire.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le commentaire voulu.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(CommentDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<CommentDetail>> GetComment([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetComment being awakened to process request...");
            try
            {
                var comment = await _commentManager.FindAsync(request.Id, request.Type, User.GetIdentityUserId());

                if (comment == null)
                {
                    return NotFound();
                }

                return Ok(comment);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetComment->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des commentaires.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des commentaires.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CommentItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CommentItem>>> GetCommentList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommentList being awakened to process request...");
            try
            {
                var commentList = _commentManager.GetCommentListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.InteractionReferenceType, User.GetIdentityUserId());
                return Ok(commentList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommentList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un commentaire.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le commentaire supprimé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeleteComment([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteComment being awakened to process request...");
            try
            {
                var comment = await _commentManager.FindAsync(request.Id, request.Type, User.GetIdentityUserId());

                if (comment == null)
                {
                    return NotFound();
                }

                await _commentManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteComment->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Response

        /// <summary>
        /// Crée une réponse.
        /// </summary>
        /// <param name="response">La réponse à créer.</param>
        /// <returns>La réponse créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ResponseDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ResponseDetail>> CreateResponse([FromBody] ResponseDetail response)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateResponse being awakened to process request...");
            try
            {
                response = await _responseManager.CreateAsync(response);
                return Ok(response);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateResponse->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une réponse.
        /// </summary>
        /// <param name="response">La réponse à modifier.</param>
        /// <returns>La réponse modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ResponseDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ResponseDetail>> UpdateResponse([FromBody] ResponseDetail response)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateResponse being awakened to process request...");
            try
            {
                response = await _responseManager.UpdateAsync(response);
                return Ok(response);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateResponse->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une réponse.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La réponse voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ResponseDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ResponseDetail>> GetResponse([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetResponse being awakened to process request...");
            try
            {
                var response = await _responseManager.FindAsync(request.Id, request.Type);

                if (response == null)
                {
                    return NotFound();
                }

                return Ok(response);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetResponse->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des réponses.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des réponses.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ResponseItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ResponseItem>>> GetResponseList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetResponseList being awakened to process request...");
            try
            {
                var responseList = _responseManager.GetResponseListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.InteractionReferenceType);
                return Ok(responseList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetResponseList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une réponse.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La réponse supprimée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeleteResponse([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteResponse being awakened to process request...");
            try
            {
                var response = await _responseManager.FindAsync(request.Id, request.Type);

                if (response == null)
                {
                    return NotFound();
                }

                await _responseManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteResponse->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Reaction

        /// <summary>
        /// Crée une réaction.
        /// </summary>
        /// <param name="reaction">La réaction à créer.</param>
        /// <param name="returnType">Le type de retour souhaité.</param>
        /// <returns>La réaction créée.</returns>
        [HttpPost("{returnType}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Object), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<Object>> CreateReaction(string returnType, [FromBody] ReactionDetail reaction)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateReaction being awakened to process request...");
            try
            {
                reaction = await _reactionManager.CreateAsync(reaction);

                if (returnType == "PublicationDetail")
                {
                    PublicationDetail publicationDetail = null;

                    if (reaction.ReferenceType == InteractionReferenceType.CommunityPublication && reaction.CommunityPublicationId.HasValue)
                    {
                        publicationDetail = await _publicationManager.FindAsync(reaction.CommunityPublicationId.Value, PublicationType.Community, User.GetIdentityUserId());
                    }
                    else if (reaction.ReferenceType == InteractionReferenceType.UserPublication && reaction.UserPublicationId.HasValue)
                    {
                        publicationDetail = await _publicationManager.FindAsync(reaction.UserPublicationId.Value, PublicationType.Person, User.GetIdentityUserId());
                    }

                    return Ok(publicationDetail);
                }
                else if (returnType == "PublicationItem")
                {
                    PublicationItem publicationItem = null;

                    if (reaction.ReferenceType == InteractionReferenceType.CommunityPublication && reaction.CommunityPublicationId.HasValue)
                    {
                        publicationItem = await _publicationManager.GetPublicationItem(reaction.CommunityPublicationId.Value, PublicationType.Community, User.GetIdentityUserId());
                    }
                    else if (reaction.ReferenceType == InteractionReferenceType.UserPublication && reaction.UserPublicationId.HasValue)
                    {
                        publicationItem = await _publicationManager.GetPublicationItem(reaction.UserPublicationId.Value, PublicationType.Person, User.GetIdentityUserId());
                    }

                    return Ok(publicationItem);
                }
                else if (returnType == "CommentDetail")
                {
                    CommentDetail commentDetail = null;

                    if (reaction.ReferenceType == InteractionReferenceType.Comment && reaction.ReactionReferenceType == ReactionReferenceType.UserPublicationComment && reaction.ReferenceId.HasValue)
                    {
                        commentDetail = await _commentManager.FindAsync(reaction.ReferenceId.Value, InteractionReferenceType.UserPublication, User.GetIdentityUserId());
                    }
                    else if (reaction.ReferenceType == InteractionReferenceType.Comment && reaction.ReactionReferenceType == ReactionReferenceType.CommunityPublicationComment && reaction.ReferenceId.HasValue)
                    {
                        commentDetail = await _commentManager.FindAsync(reaction.ReferenceId.Value, InteractionReferenceType.CommunityPublication, User.GetIdentityUserId());
                    }

                    return Ok(commentDetail);
                }
                else if (returnType == "CommentItem")
                {
                    CommentItem commentItem = null;

                    if (reaction.ReferenceType == InteractionReferenceType.Comment && reaction.ReactionReferenceType == ReactionReferenceType.UserPublicationComment && reaction.ReferenceId.HasValue)
                    {
                        commentItem = await _commentManager.GetCommentItem(reaction.ReferenceId.Value, InteractionReferenceType.UserPublication, User.GetIdentityUserId());
                    }
                    else if (reaction.ReferenceType == InteractionReferenceType.Comment && reaction.ReactionReferenceType == ReactionReferenceType.CommunityPublicationComment && reaction.ReferenceId.HasValue)
                    {
                        commentItem = await _commentManager.GetCommentItem(reaction.ReferenceId.Value, InteractionReferenceType.CommunityPublication, User.GetIdentityUserId());
                    }

                    return Ok(commentItem);
                }

                return Ok(reaction);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateReaction->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une réaction.
        /// </summary>
        /// <param name="reaction">La réaction à modifier.</param>
        /// <returns>La réaction modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ReactionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ReactionDetail>> UpdateReaction([FromBody] ReactionDetail reaction)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateReaction being awakened to process request...");
            try
            {
                reaction = await _reactionManager.UpdateAsync(reaction);
                return Ok(reaction);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateReaction->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une réaction.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La réaction voulue.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ReactionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ReactionDetail>> GetReaction([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetReaction being awakened to process request...");
            try
            {
                var reaction = await _reactionManager.FindAsync(request.Id, request.Type);

                if (reaction == null)
                {
                    return NotFound();
                }

                return Ok(reaction);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetReaction->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des réactions.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des réactions.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ReactionItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ReactionItem>>> GetReactionList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetReactionList being awakened to process request...");
            try
            {
                var reactionList = _reactionManager.GetReactionListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.InteractionReferenceType);
                return Ok(reactionList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetReactionList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une réaction.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>La réaction supprimée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeleteReaction([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteReaction being awakened to process request...");
            try
            {
                var reaction = await _reactionManager.FindAsync(request.Id, request.Type);

                if (reaction == null)
                {
                    return NotFound();
                }

                await _reactionManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteReaction->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Share

        /// <summary>
        /// Crée un partage.
        /// </summary>
        /// <param name="share">Le partage à créer.</param>
        /// <param name="returnType">Le type de retour souhaité.</param>
        /// <returns>Le partage créé.</returns>
        [HttpPost("{returnType}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Object), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<Object>> CreateShare(string returnType, [FromBody] ShareDetail share)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateShare being awakened to process request...");
            try
            {
                share = await _shareManager.CreateAsync(share);

                if (returnType == "PublicationDetail")
                {
                    PublicationDetail publicationDetail = null;

                    if (share.ReferenceType == InteractionReferenceType.CommunityPublication && share.CommunityPublicationId.HasValue)
                    {
                        publicationDetail = await _publicationManager.FindAsync(share.CommunityPublicationId.Value, PublicationType.Community, User.GetIdentityUserId());
                    }
                    else if (share.ReferenceType == InteractionReferenceType.UserPublication && share.UserPublicationId.HasValue)
                    {
                        publicationDetail = await _publicationManager.FindAsync(share.UserPublicationId.Value, PublicationType.Person, User.GetIdentityUserId());
                    }

                    return Ok(publicationDetail);
                }
                else if (returnType == "PublicationItem")
                {
                    PublicationItem publicationItem = null;

                    if (share.ReferenceType == InteractionReferenceType.CommunityPublication && share.CommunityPublicationId.HasValue)
                    {
                        publicationItem = await _publicationManager.GetPublicationItem(share.CommunityPublicationId.Value, PublicationType.Community, User.GetIdentityUserId());
                    }
                    else if (share.ReferenceType == InteractionReferenceType.UserPublication && share.UserPublicationId.HasValue)
                    {
                        publicationItem = await _publicationManager.GetPublicationItem(share.UserPublicationId.Value, PublicationType.Person, User.GetIdentityUserId());
                    }

                    return Ok(publicationItem);
                }

                return Ok(share);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateShare->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un partage.
        /// </summary>
        /// <param name="share">Le partage à modifier.</param>
        /// <returns>Le partage modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ShareDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ShareDetail>> UpdateShare([FromBody] ShareDetail share)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateShare being awakened to process request...");
            try
            {
                share = await _shareManager.UpdateAsync(share);
                return Ok(share);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateShare->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un partage.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le partage voulu.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(ShareDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ShareDetail>> GetShare([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetShare being awakened to process request...");
            try
            {
                var share = await _shareManager.FindAsync(request.Id, request.Type);

                if (share == null)
                {
                    return NotFound();
                }

                return Ok(share);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetShare->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des partages.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des partages.</returns>
        [HttpPost]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ShareItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ShareItem>>> GetShareList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetShareList being awakened to process request...");
            try
            {
                var shareList = _shareManager.GetShareListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters, searchRequest.InteractionReferenceType);
                return Ok(shareList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetShareList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un partage.
        /// </summary>
        /// <param name="request">Les informations de la requête.</param>
        /// <returns>Le partage supprimé.</returns>
        [HttpPatch]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Guid), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Guid>> DeleteShare([FromBody] InteractionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteShare being awakened to process request...");
            try
            {
                var share = await _shareManager.FindAsync(request.Id, request.Type);

                if (share == null)
                {
                    return NotFound();
                }

                await _shareManager.DeleteAsync(request.Id, request.Type);
                return Ok(request.Id);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteShare->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion
    }
}