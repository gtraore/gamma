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
    /// Représente le contrôleur des opérations du module Shopping.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Shopping")]
    public class ShoppingController : Controller
    {
        private const string connectedRole = "Employee,Delivrer,Provider,Person";
        private const string employeeProviderPersonRole = "Employee,Provider,Person";
        private const string employeeDelivrerRole = "Employee,Delivrer";
        private const string employeeProviderRole = "Employee,Provider";
        private const string employeePersonRole = "Employee,Person";
        private const string employeeRole = "Employee";
        private const string delivrerRole = "Delivrer";
        private const string providerRole = "Provider";
        private const string personRole = "Person";

        private IDelivrerManager _delivrerManager;
        private IProviderManager _providerManager;
        private ICommunicationManager _communicationManager;
        private IMenuTypeManager _menuTypeManager;
        private IMenuManager _menuManager;
        private IDishCategoryManager _dishCategoryManager;
        private IDishManager _dishManager;
        private IIngredientManager _ingredientManager;
        private IProductCategoryManager _productCategoryManager;
        private IProductManager _productManager;
        private IToolCategoryManager _toolCategoryManager;
        private IToolManager _toolManager;
        private IPromotionManager _promotionManager;
        private IBasketManager _basketManager;
        private ICommandManager _commandManager;
        private IConfigurationRoot _config;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ShoppingController"/>.
        /// </summary>
        /// <param name="delivrerManager">Le gestionnaire des livreurs.</param>
        /// <param name="providerManager">Le gestionnaire des fournisseurs.</param>
        /// <param name="communicationManager">Le gestionnaire des communications.</param>
        /// <param name="menuTypeManager">Le gestionnaire des types de menu.</param>
        /// <param name="menuManager">Le gestionnaire des menus.</param>
        /// <param name="dishCategoryManager">Le gestionnaire des catégories de plat.</param>
        /// <param name="dishManager">Le gestionnaire des plats.</param>
        /// <param name="ingredientManager">Le gestionnaire des ingrédients.</param>
        /// <param name="productCategoryManager">Le gestionnaire des catégories de produit.</param>
        /// <param name="productManager">Le gestionnaire des produits.</param>
        /// <param name="toolCategoryManager">Le gestionnaire des catégories d'outil.</param>
        /// <param name="toolManager">Le gestionnaire des outils.</param>
        /// <param name="promotionManager">Le gestionnaire des promotions.</param>
        /// <param name="basketManager">Le gestionnaire des paniers.</param>
        /// <param name="commandManager">Le gestionnaire des commandes.</param>
        /// <param name="configuration">La configuration de l'application.</param>
        public ShoppingController(IDelivrerManager delivrerManager, 
            IProviderManager providerManager, ICommunicationManager communicationManager, 
            IMenuTypeManager menuTypeManager, IMenuManager menuManager, IDishCategoryManager dishCategoryManager, 
            IDishManager dishManager, IIngredientManager ingredientManager, IProductCategoryManager productCategoryManager, 
            IProductManager productManager, IToolCategoryManager toolCategoryManager, IToolManager toolManager, 
            IPromotionManager promotionManager, IBasketManager basketManager, ICommandManager commandManager,
            IConfigurationRoot configuration)
        {
            _delivrerManager = delivrerManager;
            _providerManager = providerManager;
            _communicationManager = communicationManager;
            _menuTypeManager = menuTypeManager;
            _menuManager = menuManager;
            _dishCategoryManager = dishCategoryManager;
            _dishManager = dishManager;
            _ingredientManager = ingredientManager;
            _productCategoryManager = productCategoryManager;
            _productManager = productManager;
            _toolCategoryManager = toolCategoryManager;
            _toolManager = toolManager;
            _promotionManager = promotionManager;
            _commandManager = commandManager;
            _basketManager = basketManager;

            _config = configuration;
        }

        #region Delivrer

        /// <summary>
        /// Enregistre un livreur.
        /// </summary>
        /// <param name="registerDelivrerInfo">Le livreur à créer.</param>
        /// <returns>Le livreur créé.</returns>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(DelivrerDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<DelivrerDetail>> RegisterDelivrer([FromBody] RegisterDelivrerRequest registerDelivrerInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RegisterDelivrer being awakened to process request...");
            try
            {
                var delivrer = await _delivrerManager.RegisterAsync(registerDelivrerInfo);

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = delivrer.UserId,
                    ReceiverUserId = delivrer.UserId,
                    TemplateCode = "CreationCompteEmploye"
                }, SendCommunicationMode.All, new Dictionary<string, string>());

                return Ok(delivrer);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.RegisterDelivrer->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RegisterDelivrer->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée un livreur.
        /// </summary>
        /// <param name="delivrer">Le livreur à créer.</param>
        /// <returns>Le livreur créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DelivrerDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<DelivrerDetail>> CreateDelivrer([FromBody] DelivrerDetail delivrer)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateDelivrer being awakened to process request...");
            try
            {
                string newPassword = PasswordUtils.GenerateTemporaryPassword();

                delivrer = await _delivrerManager.CreateAsync(delivrer, newPassword);

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.motdepasse}"] = newPassword,
                    ["{data.identifiant}"] = delivrer.Email ?? delivrer.Phone
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = delivrer.UserId,
                    ReceiverUserId = delivrer.UserId,
                    TemplateCode = "CreationCompteEmployeSysteme"
                }, SendCommunicationMode.All, messageParams);

                return Ok(delivrer);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateDelivrer->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateDelivrer->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un livreur.
        /// </summary>
        /// <param name="delivrer">Le livreur à modifier.</param>
        /// <returns>Le livreur modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeDelivrerRole)]
        [ProducesResponseType(typeof(DelivrerDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<DelivrerDetail>> UpdateDelivrer([FromBody] DelivrerDetail delivrer)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateDelivrer being awakened to process request...");
            try
            {
                #region identityAuthorization
                var authDelivrer = await _delivrerManager.FindAsync(delivrer.UserId);
                if (!User.ValidateIdentityAuthorisation(authDelivrer.UserId)) return Unauthorized();
                #endregion

                delivrer = await _delivrerManager.UpdateAsync(delivrer);
                return Ok(delivrer);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateDelivrer->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un livreur.
        /// </summary>
        /// <param name="delivrerId">L'id du livreur.</param>
        /// <returns>Le livreur voulu.</returns>
        [HttpGet("{delivrerId}")]
        [Authorize(Roles = employeeDelivrerRole)]
        [ProducesResponseType(typeof(DelivrerDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<DelivrerDetail>> GetDelivrer(Guid delivrerId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDelivrer being awakened to process request...");
            try
            {
                var delivrer = await _delivrerManager.FindAsync(delivrerId);

                if (delivrer == null)
                {
                    return NotFound();
                }

                #region identityAuthorization
                var authDelivrer = await _delivrerManager.FindAsync(delivrer.UserId);
                if (!User.ValidateIdentityAuthorisation(authDelivrer.UserId)) return Unauthorized();
                #endregion

                return Ok(delivrer);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDelivrer->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des livreurs.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des livreurs.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<DelivrerItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<DelivrerItem>>> GetDelivrerList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDelivrerList being awakened to process request...");
            try
            {
                var delivrerList = _delivrerManager.GetDelivrerListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(delivrerList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDelivrerList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un livreur.
        /// </summary>
        /// <param name="id">L'id du livreur à supprimer.</param>
        /// <returns>Le livreur supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Delivrer), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Delivrer>> DeleteDelivrer(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteDelivrer being awakened to process request...");
            try
            {
                var delivrer = await _delivrerManager.FindAsync(id);

                if (delivrer == null)
                {
                    return NotFound();
                }

                var result = await _delivrerManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteDelivrer->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un livreur.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur lié au livreur voulu.</param>
        /// <returns>Le livreur voulu.</returns>
        [HttpGet("{userId}")]
        [Authorize(Roles = employeeDelivrerRole)]
        [ProducesResponseType(typeof(DelivrerDetail), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<DelivrerDetail>> GetDelivrerByUser(Guid userId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDelivrerByUser being awakened to process request...");
            try
            {
                #region identityAuthorization
                if (!User.ValidateIdentityAuthorisation(userId)) return Unauthorized();
                #endregion

                var delivrer = await _delivrerManager.FindAsync(userId);

                if (delivrer == null)
                {
                    return NotFound();
                }

                return Ok(delivrer);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDelivrerByUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Provider

        /// <summary>
        /// Enregistre un fournisseur.
        /// </summary>
        /// <param name="registerProviderInfo">Le fournisseur à créer.</param>
        /// <returns>Le fournisseur créé.</returns>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ProviderDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ProviderDetail>> RegisterProvider([FromBody] RegisterProviderRequest registerProviderInfo)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RegisterProvider being awakened to process request...");
            try
            {
                var provider = await _providerManager.RegisterAsync(registerProviderInfo);

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = provider.UserId,
                    ReceiverUserId = provider.UserId,
                    TemplateCode = "CreationCompteEmploye"
                }, SendCommunicationMode.All, new Dictionary<string, string>());

                return Ok(provider);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.RegisterProvider->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RegisterProvider->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Crée un fournisseur.
        /// </summary>
        /// <param name="provider">Le fournisseur à créer.</param>
        /// <returns>Le fournisseur créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProviderDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ProviderDetail>> CreateProvider([FromBody] ProviderDetail provider)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateProvider being awakened to process request...");
            try
            {
                string newPassword = PasswordUtils.GenerateTemporaryPassword();

                provider = await _providerManager.CreateAsync(provider, newPassword);

                Dictionary<string, string> messageParams = new Dictionary<string, string>
                {
                    ["{data.motdepasse}"] = newPassword,
                    ["{data.identifiant}"] = provider.Email ?? provider.Phone
                };

                await _communicationManager.CreateAsync(new Communication
                {
                    SenderUserId = provider.UserId,
                    ReceiverUserId = provider.UserId,
                    TemplateCode = "CreationCompteEmployeSysteme"
                }, SendCommunicationMode.All, messageParams);

                return Ok(provider);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateProvider->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateProvider->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un fournisseur.
        /// </summary>
        /// <param name="provider">Le fournisseur à modifier.</param>
        /// <returns>Le fournisseur modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeProviderRole)]
        [ProducesResponseType(typeof(ProviderDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ProviderDetail>> UpdateProvider([FromBody] ProviderDetail provider)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateProvider being awakened to process request...");
            try
            {
                #region identityAuthorization
                var authProvider = await _providerManager.FindAsync(provider.UserId);
                if (!User.ValidateIdentityAuthorisation(authProvider.UserId)) return Unauthorized();
                #endregion

                provider = await _providerManager.UpdateAsync(provider);
                return Ok(provider);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateProvider->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un fournisseur.
        /// </summary>
        /// <param name="providerId">L'id du fournisseur.</param>
        /// <returns>Le fournisseur voulu.</returns>
        [HttpGet("{providerId}")]
        [Authorize(Roles = employeeProviderRole)]
        [ProducesResponseType(typeof(ProviderDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ProviderDetail>> GetProvider(Guid providerId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProvider being awakened to process request...");
            try
            {
                var provider = await _providerManager.FindAsync(providerId);

                if (provider == null)
                {
                    return NotFound();
                }

                #region identityAuthorization
                var authProvider = await _providerManager.FindAsync(provider.UserId);
                if (!User.ValidateIdentityAuthorisation(authProvider.UserId)) return Unauthorized();
                #endregion

                return Ok(provider);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProvider->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des fournisseurs.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des fournisseurs.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ProviderItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ProviderItem>>> GetProviderList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProviderList being awakened to process request...");
            try
            {
                var providerList = _providerManager.GetProviderListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(providerList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProviderList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un fournisseur.
        /// </summary>
        /// <param name="id">L'id du fournisseur à supprimer.</param>
        /// <returns>Le fournisseur supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Provider), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Provider>> DeleteProvider(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteProvider being awakened to process request...");
            try
            {
                var provider = await _providerManager.FindAsync(id);

                if (provider == null)
                {
                    return NotFound();
                }

                var result = await _providerManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteProvider->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un fournisseur.
        /// </summary>
        /// <param name="userId">L'id de l'utilisateur lié au fournisseur voulu.</param>
        /// <returns>Le fournisseur voulu.</returns>
        [HttpGet("{userId}")]
        [Authorize(Roles = employeeProviderRole)]
        [ProducesResponseType(typeof(ProviderDetail), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ProviderDetail>> GetProviderByUser(Guid userId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProviderByUser being awakened to process request...");
            try
            {
                #region identityAuthorization
                if (!User.ValidateIdentityAuthorisation(userId)) return Unauthorized();
                #endregion

                var provider = await _providerManager.FindAsync(userId);

                if (provider == null)
                {
                    return NotFound();
                }

                return Ok(provider);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProviderByUser->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Menu

        /// <summary>
        /// Crée un menu.
        /// </summary>
        /// <param name="menu">Le menu à créer.</param>
        /// <returns>Le menu créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<MenuDetail>> CreateMenu([FromBody] MenuDetail menu)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateMenu being awakened to process request...");
            try
            {
                menu = await _menuManager.CreateAsync(menu);
                return Ok(menu);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateMenu->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateMenu->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un menu.
        /// </summary>
        /// <param name="menu">Le menu à modifier.</param>
        /// <returns>Le menu modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<MenuDetail>> UpdateMenu([FromBody] MenuDetail menu)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateMenu being awakened to process request...");
            try
            {
                menu = await _menuManager.UpdateAsync(menu);
                return Ok(menu);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateMenu->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un menu.
        /// </summary>
        /// <param name="menuId">L'id du menu.</param>
        /// <returns>Le menu voulu.</returns>
        [HttpGet("{menuId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<MenuDetail>> GetMenu(Guid menuId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMenu being awakened to process request...");
            try
            {
                var menu = await _menuManager.FindAsync(menuId);

                if (menu == null)
                {
                    return NotFound();
                }

                return Ok(menu);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMenu->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des menus.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des menus.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<MenuItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<MenuItem>>> GetMenuList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMenuList being awakened to process request...");
            try
            {
                var menuList = _menuManager.GetMenuListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(menuList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMenuList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un menu.
        /// </summary>
        /// <param name="id">L'id du menu à supprimer.</param>
        /// <returns>Le menu supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Menu), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Menu>> DeleteMenu(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteMenu being awakened to process request...");
            try
            {
                var menu = await _menuManager.FindAsync(id);

                if (menu == null)
                {
                    return NotFound();
                }

                var result = await _menuManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteMenu->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Dish

        /// <summary>
        /// Crée un plat.
        /// </summary>
        /// <param name="dish">Le plat à créer.</param>
        /// <returns>Le plat créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<DishDetail>> CreateDish([FromBody] DishDetail dish)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateDish being awakened to process request...");
            try
            {
                dish = await _dishManager.CreateAsync(dish);
                return Ok(dish);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateDish->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateDish->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un plat.
        /// </summary>
        /// <param name="dish">Le plat à modifier.</param>
        /// <returns>Le plat modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<DishDetail>> UpdateDish([FromBody] DishDetail dish)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateDish being awakened to process request...");
            try
            {
                dish = await _dishManager.UpdateAsync(dish);
                return Ok(dish);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateDish->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie les ingredients d'un plat.
        /// </summary>
        /// <param name="dish">Les informations de la requête.</param>
        /// <returns>Le plat modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<DishDetail>> UpdateDishIngredients([FromBody] UpdateDishIngredientsRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateDishIngredients being awakened to process request...");
            try
            {
                var dish = await _dishManager.UpdateDishIngredientsAsync(request.Id, request.Ingredients);
                return Ok(dish);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateDishIngredients->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un plat.
        /// </summary>
        /// <param name="dishId">L'id du plat.</param>
        /// <returns>Le plat voulu.</returns>
        [HttpGet("{dishId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<DishDetail>> GetDish(Guid dishId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDish being awakened to process request...");
            try
            {
                var dish = await _dishManager.FindAsync(dishId);

                if (dish == null)
                {
                    return NotFound();
                }

                return Ok(dish);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDish->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des plats.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des plats.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<DishItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<DishItem>>> GetDishList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDishList being awakened to process request...");
            try
            {
                var dishList = _dishManager.GetDishListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(dishList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDishList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un plat.
        /// </summary>
        /// <param name="id">L'id du plat à supprimer.</param>
        /// <returns>Le plat supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Dish), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Dish>> DeleteDish(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteDish being awakened to process request...");
            try
            {
                var dish = await _dishManager.FindAsync(id);

                if (dish == null)
                {
                    return NotFound();
                }

                var result = await _dishManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteDish->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Ingredient

        /// <summary>
        /// Crée un ingrédient.
        /// </summary>
        /// <param name="ingredient">L'ingrédient à créer.</param>
        /// <returns>L'ingrédient créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Ingredient), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<Ingredient>> CreateIngredient([FromBody] Ingredient ingredient)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateIngredient being awakened to process request...");
            try
            {
                ingredient = await _ingredientManager.CreateAsync(ingredient);
                return Ok(ingredient);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateIngredient->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateIngredient->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un ingrédient.
        /// </summary>
        /// <param name="ingredient">L'ingrédient à modifier.</param>
        /// <returns>L'ingrédient modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Ingredient), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<Ingredient>> UpdateIngredient([FromBody] Ingredient ingredient)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateIngredient being awakened to process request...");
            try
            {
                ingredient = await _ingredientManager.UpdateAsync(ingredient);
                return Ok(ingredient);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateIngredient->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un ingrédient.
        /// </summary>
        /// <param name="ingredientId">L'id de l'ingrédient.</param>
        /// <returns>L'ingrédient voulu.</returns>
        [HttpGet("{ingredientId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Ingredient), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Ingredient>> GetIngredient(Guid ingredientId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetIngredient being awakened to process request...");
            try
            {
                var ingredient = await _ingredientManager.FindAsync(ingredientId);

                if (ingredient == null)
                {
                    return NotFound();
                }

                return Ok(ingredient);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetIngredient->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des ingrédients.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des ingrédients.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<Ingredient>), 200)]
        public async Task<ActionResult<DefaultSearchResults<Ingredient>>> GetIngredientList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetIngredientList being awakened to process request...");
            try
            {
                var ingredientList = _ingredientManager.GetIngredientListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(ingredientList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetIngredientList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des ingrédients en fonction de Ids.
        /// </summary>
        /// <param name="dishId">L'Id du plat.</param>
        /// <param name="ingredientIdList">La liste des Ids d'ingrédient.</param>
        /// <returns>La liste des ingrédients.</returns>
        [HttpPost("{dishId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(List<DishIngredient>), 200)]
        public async Task<ActionResult<List<DishIngredient>>> GetIngredientListFromIds(Guid dishId,[FromBody] List<Guid> ingredientIdList)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetIngredientListFromIds being awakened to process request...");
            try
            {
                var ingredientList = new List<DishIngredient>();

                foreach (Guid id in ingredientIdList)
                {
                    var ingredient = await _ingredientManager.FindAsync(id);
                    var dish = await _dishManager.FindAsync(dishId);
                    var dishIngredient = dish.PossibleIngredients.FirstOrDefault(x => x.IngredientId == id);

                    var includeOption = IncludeIngredientOption.Free;
                    decimal includePricing = 0;

                    if (dishIngredient != null)
                    {
                        includeOption = dishIngredient.IncludeOption;
                        includePricing = dishIngredient.IncludePricing;
                    }

                    ingredientList.Add(new DishIngredient
                    {
                        IngredientId = ingredient.Id,
                        Ingredient = ingredient,
                        IncludeOption = includeOption,
                        IncludePricing = includePricing
                    });
                }

                return Ok(ingredientList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetIngredientListFromIds->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un ingrédient.
        /// </summary>
        /// <param name="id">L'id de l'ingrédient à supprimer.</param>
        /// <returns>L'ingrédient supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Ingredient), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Ingredient>> DeleteIngredient(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteIngredient being awakened to process request...");
            try
            {
                var ingredient = await _ingredientManager.FindAsync(id);

                if (ingredient == null)
                {
                    return NotFound();
                }

                ingredient = await _ingredientManager.DeleteAsync(id);
                return Ok(ingredient);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteIngredient->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Product

        /// <summary>
        /// Crée un produit.
        /// </summary>
        /// <param name="product">Le produit à créer.</param>
        /// <returns>Le produit créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ProductDetail>> CreateProduct([FromBody] ProductDetail product)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateProduct being awakened to process request...");
            try
            {
                product = await _productManager.CreateAsync(product);
                return Ok(product);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateProduct->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateProduct->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un produit.
        /// </summary>
        /// <param name="product">Le produit à modifier.</param>
        /// <returns>Le produit modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ProductDetail>> UpdateProduct([FromBody] ProductDetail product)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateProduct being awakened to process request...");
            try
            {
                product = await _productManager.UpdateAsync(product);
                return Ok(product);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateProduct->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un produit.
        /// </summary>
        /// <param name="productId">L'id du produit.</param>
        /// <returns>Le produit voulu.</returns>
        [HttpGet("{productId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ProductDetail>> GetProduct(Guid productId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProduct being awakened to process request...");
            try
            {
                var product = await _productManager.FindAsync(productId);

                if (product == null)
                {
                    return NotFound();
                }

                return Ok(product);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProduct->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des produits.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des produits.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ProductItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ProductItem>>> GetProductList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProductList being awakened to process request...");
            try
            {
                var productList = _productManager.GetProductListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(productList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProductList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un produit.
        /// </summary>
        /// <param name="id">L'id du produit à supprimer.</param>
        /// <returns>Le produit supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Product), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Product>> DeleteProduct(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteProduct being awakened to process request...");
            try
            {
                var product = await _productManager.FindAsync(id);

                if (product == null)
                {
                    return NotFound();
                }

                var result = await _productManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteProduct->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Tool

        /// <summary>
        /// Crée un outil.
        /// </summary>
        /// <param name="tool">L'outil à créer.</param>
        /// <returns>L'outil créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ToolDetail>> CreateTool([FromBody] ToolDetail tool)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateTool being awakened to process request...");
            try
            {
                tool = await _toolManager.CreateAsync(tool);
                return Ok(tool);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateTool->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateTool->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un outil.
        /// </summary>
        /// <param name="tool">L'outil à modifier.</param>
        /// <returns>L'outil modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ToolDetail>> UpdateTool([FromBody] ToolDetail tool)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateTool being awakened to process request...");
            try
            {
                tool = await _toolManager.UpdateAsync(tool);
                return Ok(tool);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateTool->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un outil.
        /// </summary>
        /// <param name="toolId">L'id de l'outil.</param>
        /// <returns>L'outil voulu.</returns>
        [HttpGet("{toolId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ToolDetail>> GetTool(Guid toolId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetTool being awakened to process request...");
            try
            {
                var tool = await _toolManager.FindAsync(toolId);

                if (tool == null)
                {
                    return NotFound();
                }

                return Ok(tool);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetTool->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des outils.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des outils.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<ToolItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<ToolItem>>> GetToolList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetToolList being awakened to process request...");
            try
            {
                var toolList = _toolManager.GetToolListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(toolList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetToolList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un outil.
        /// </summary>
        /// <param name="id">L'id de l'outil à supprimer.</param>
        /// <returns>L'outil supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Tool), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Tool>> DeleteTool(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteTool being awakened to process request...");
            try
            {
                var tool = await _toolManager.FindAsync(id);

                if (tool == null)
                {
                    return NotFound();
                }

                var result = await _toolManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteTool->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Promotion

        /// <summary>
        /// Crée une promotion.
        /// </summary>
        /// <param name="promotion">La promotion à créer.</param>
        /// <returns>La promotion créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(PromotionDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<PromotionDetail>> CreatePromotion([FromBody] PromotionDetail promotion)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreatePromotion being awakened to process request...");
            try
            {
                promotion = await _promotionManager.CreateAsync(promotion);
                return Ok(promotion);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreatePromotion->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreatePromotion->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une promotion.
        /// </summary>
        /// <param name="promotion">La promotion à modifier.</param>
        /// <returns>La promotion modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(PromotionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<PromotionDetail>> UpdatePromotion([FromBody] PromotionDetail promotion)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdatePromotion being awakened to process request...");
            try
            {
                promotion = await _promotionManager.UpdateAsync(promotion);
                return Ok(promotion);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdatePromotion->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une promotion.
        /// </summary>
        /// <param name="promotionId">L'id de la promotion.</param>
        /// <returns>La promotion voulu.</returns>
        [HttpGet("{promotionId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(PromotionDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<PromotionDetail>> GetPromotion(Guid promotionId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPromotion being awakened to process request...");
            try
            {
                var promotion = await _promotionManager.FindAsync(promotionId);

                if (promotion == null)
                {
                    return NotFound();
                }

                return Ok(promotion);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPromotion->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des promotions.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des promotions.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<PromotionItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<PromotionItem>>> GetPromotionList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPromotionList being awakened to process request...");
            try
            {
                var promotionList = _promotionManager.GetPromotionListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(promotionList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetPromotionList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une promotion.
        /// </summary>
        /// <param name="id">L'id de la promotion à supprimer.</param>
        /// <returns>La promotion supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(Promotion), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Promotion>> DeletePromotion(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeletePromotion being awakened to process request...");
            try
            {
                var promotion = await _promotionManager.FindAsync(id);

                if (promotion == null)
                {
                    return NotFound();
                }

                var result = await _promotionManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeletePromotion->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region MenuType

        /// <summary>
        /// Crée un type de menu.
        /// </summary>
        /// <param name="menuType">Le type de menu à créer.</param>
        /// <returns>Le type de menu créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuType), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<MenuType>> CreateMenuType([FromBody] MenuType menuType)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateMenuType being awakened to process request...");
            try
            {
                menuType = await _menuTypeManager.CreateAsync(menuType);
                return Ok(menuType);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateMenuType->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateMenuType->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un type de menu.
        /// </summary>
        /// <param name="menuType">Le type de menu à modifier.</param>
        /// <returns>Le type de menu modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuType), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<MenuType>> UpdateMenuType([FromBody] MenuType menuType)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateMenuType being awakened to process request...");
            try
            {
                menuType = await _menuTypeManager.UpdateAsync(menuType);
                return Ok(menuType);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateMenuType->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient un type de menu.
        /// </summary>
        /// <param name="menuTypeId">L'id du type de menu.</param>
        /// <returns>Le type de menu voulu.</returns>
        [HttpGet("{menuTypeId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuType), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<MenuType>> GetMenuType(Guid menuTypeId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMenuType being awakened to process request...");
            try
            {
                var menuType = await _menuTypeManager.FindAsync(menuTypeId);

                if (menuType == null)
                {
                    return NotFound();
                }

                return Ok(menuType);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMenuType->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des types de menu.
        /// </summary>
        /// <returns>La liste des types de menu.</returns>
        [HttpGet]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(List<MenuType>), 200)]
        public async Task<ActionResult<List<MenuType>>> GetMenuTypeList()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetMenuTypeList being awakened to process request...");
            try
            {
                var menuTypeList = await _menuTypeManager.AllAsync();
                return Ok(menuTypeList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetMenuTypeList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un type de menu.
        /// </summary>
        /// <param name="id">L'id du type de menu à supprimer.</param>
        /// <returns>Le type de menu supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(MenuType), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<MenuType>> DeleteMenuType(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteMenuType being awakened to process request...");
            try
            {
                var menuType = await _menuTypeManager.FindAsync(id);

                if (menuType == null)
                {
                    return NotFound();
                }

                menuType = await _menuTypeManager.DeleteAsync(id);
                return Ok(menuType);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteMenuType->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region DishCategory

        /// <summary>
        /// Crée une catégorie de plat.
        /// </summary>
        /// <param name="dishCategory">La catégorie de plat à créer.</param>
        /// <returns>La catégorie de plat créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishCategory), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<DishCategory>> CreateDishCategory([FromBody] DishCategory dishCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateDishCategory being awakened to process request...");
            try
            {
                dishCategory = await _dishCategoryManager.CreateAsync(dishCategory);
                return Ok(dishCategory);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateDishCategory->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateDishCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une catégorie de plat.
        /// </summary>
        /// <param name="dishCategory">La catégorie de plat à modifier.</param>
        /// <returns>La catégorie de plat modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<DishCategory>> UpdateDishCategory([FromBody] DishCategory dishCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateDishCategory being awakened to process request...");
            try
            {
                dishCategory = await _dishCategoryManager.UpdateAsync(dishCategory);
                return Ok(dishCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateDishCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une catégorie de plat.
        /// </summary>
        /// <param name="dishCategoryId">L'id de la catégorie de plat.</param>
        /// <returns>La catégorie de plat voulu.</returns>
        [HttpGet("{dishCategoryId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<DishCategory>> GetDishCategory(Guid dishCategoryId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDishCategory being awakened to process request...");
            try
            {
                var dishCategory = await _dishCategoryManager.FindAsync(dishCategoryId);

                if (dishCategory == null)
                {
                    return NotFound();
                }

                return Ok(dishCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDishCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des catégories de plat.
        /// </summary>
        /// <returns>La liste des catégories de plat.</returns>
        [HttpGet]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(List<DishCategory>), 200)]
        public async Task<ActionResult<List<DishCategory>>> GetDishCategoryList()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetDishCategoryList being awakened to process request...");
            try
            {
                var dishCategoryList = await _dishCategoryManager.AllAsync();
                return Ok(dishCategoryList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetDishCategoryList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une catégorie de plat.
        /// </summary>
        /// <param name="id">L'id de la catégorie de plat à supprimer.</param>
        /// <returns>La catégorie de plat supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(DishCategory), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<DishCategory>> DeleteDishCategory(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteDishCategory being awakened to process request...");
            try
            {
                var dishCategory = await _dishCategoryManager.FindAsync(id);

                if (dishCategory == null)
                {
                    return NotFound();
                }

                dishCategory = await _dishCategoryManager.DeleteAsync(id);
                return Ok(dishCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteDishCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region ProductCategory

        /// <summary>
        /// Crée une catégorie de produit.
        /// </summary>
        /// <param name="productCategory">La catégorie de produit à créer.</param>
        /// <returns>La catégorie de produit créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductCategory), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ProductCategory>> CreateProductCategory([FromBody] ProductCategory productCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateProductCategory being awakened to process request...");
            try
            {
                productCategory = await _productCategoryManager.CreateAsync(productCategory);
                return Ok(productCategory);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateProductCategory->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateProductCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une catégorie de produit.
        /// </summary>
        /// <param name="productCategory">La catégorie de produit à modifier.</param>
        /// <returns>La catégorie de produit modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ProductCategory>> UpdateProductCategory([FromBody] ProductCategory productCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateProductCategory being awakened to process request...");
            try
            {
                productCategory = await _productCategoryManager.UpdateAsync(productCategory);
                return Ok(productCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateProductCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une catégorie de produit.
        /// </summary>
        /// <param name="productCategoryId">L'id de la catégorie de produit.</param>
        /// <returns>La catégorie de produit voulu.</returns>
        [HttpGet("{productCategoryId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ProductCategory>> GetProductCategory(Guid productCategoryId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProductCategory being awakened to process request...");
            try
            {
                var productCategory = await _productCategoryManager.FindAsync(productCategoryId);

                if (productCategory == null)
                {
                    return NotFound();
                }

                return Ok(productCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProductCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des catégories de produit.
        /// </summary>
        /// <returns>La liste des catégories de produit.</returns>
        [HttpGet]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(List<ProductCategory>), 200)]
        public async Task<ActionResult<List<ProductCategory>>> GetProductCategoryList()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetProductCategoryList being awakened to process request...");
            try
            {
                var productCategoryList = await _productCategoryManager.AllAsync();
                return Ok(productCategoryList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetProductCategoryList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une catégorie de produit.
        /// </summary>
        /// <param name="id">L'id de la catégorie de produit à supprimer.</param>
        /// <returns>La catégorie de produit supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ProductCategory), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ProductCategory>> DeleteProductCategory(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteProductCategory being awakened to process request...");
            try
            {
                var productCategory = await _productCategoryManager.FindAsync(id);

                if (productCategory == null)
                {
                    return NotFound();
                }

                productCategory = await _productCategoryManager.DeleteAsync(id);
                return Ok(productCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteProductCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region ToolCategory

        /// <summary>
        /// Crée une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategory">La catégorie d'outil à créer.</param>
        /// <returns>La catégorie d'outil créé.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolCategory), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<ToolCategory>> CreateToolCategory([FromBody] ToolCategory toolCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateToolCategory being awakened to process request...");
            try
            {
                toolCategory = await _toolCategoryManager.CreateAsync(toolCategory);
                return Ok(toolCategory);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateToolCategory->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateToolCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategory">La catégorie d'outil à modifier.</param>
        /// <returns>La catégorie d'outil modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<ToolCategory>> UpdateToolCategory([FromBody] ToolCategory toolCategory)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateToolCategory being awakened to process request...");
            try
            {
                toolCategory = await _toolCategoryManager.UpdateAsync(toolCategory);
                return Ok(toolCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateToolCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une catégorie d'outil.
        /// </summary>
        /// <param name="toolCategoryId">L'id de la catégorie d'outil.</param>
        /// <returns>La catégorie d'outil voulu.</returns>
        [HttpGet("{toolCategoryId}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolCategory), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ToolCategory>> GetToolCategory(Guid toolCategoryId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetToolCategory being awakened to process request...");
            try
            {
                var toolCategory = await _toolCategoryManager.FindAsync(toolCategoryId);

                if (toolCategory == null)
                {
                    return NotFound();
                }

                return Ok(toolCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetToolCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des catégorie d'outil.
        /// </summary>
        /// <returns>La liste des catégorie d'outil.</returns>
        [HttpGet]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(List<ToolCategory>), 200)]
        public async Task<ActionResult<List<ToolCategory>>> GetToolCategoryList()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetToolCategoryList being awakened to process request...");
            try
            {
                var toolCategoryList = await _toolCategoryManager.AllAsync();
                return Ok(toolCategoryList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetToolCategoryList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une catégorie d'outil.
        /// </summary>
        /// <param name="id">L'id de la catégorie d'outil à supprimer.</param>
        /// <returns>La catégorie d'outil supprimé.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(ToolCategory), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<ToolCategory>> DeleteToolCategory(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteToolCategory being awakened to process request...");
            try
            {
                var toolCategory = await _toolCategoryManager.FindAsync(id);

                if (toolCategory == null)
                {
                    return NotFound();
                }

                toolCategory = await _toolCategoryManager.DeleteAsync(id);
                return Ok(toolCategory);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteToolCategory->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Command

        /// <summary>
        /// Crée une commande.
        /// </summary>
        /// <param name="command">La commande à créer.</param>
        /// <returns>La commande créée.</returns>
        [HttpPost]
        [Authorize(Roles = employeeRole)]
        [ProducesResponseType(typeof(CommandDetail), 200)]
        [ProducesResponseType(typeof(void), 400)]
        public async Task<ActionResult<CommandDetail>> CreateCommand([FromBody] CommandDetail command)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CreateCommand being awakened to process request...");
            try
            {
                command = await _commandManager.CreateAsync(command);
                return Ok(command);
            }
            catch (ExistingAccountException e)
            {
                LogProvider.CurrentDefaultLogger.Warning(e, $"{this.GetType().Name}.CreateCommand->ExistingAccountException: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.CreateCommand->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie une commande.
        /// </summary>
        /// <param name="command">La commande à modifier.</param>
        /// <returns>La commande modifiée.</returns>
        [HttpPatch]
        [Authorize(Roles = employeeProviderPersonRole)]
        [ProducesResponseType(typeof(CommandDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<CommandDetail>> UpdateCommand([FromBody] CommandDetail command)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateCommand being awakened to process request...");
            try
            {
                command = await _commandManager.UpdateAsync(command);
                return Ok(command);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateCommand->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient une commande.
        /// </summary>
        /// <param name="commandId">L'id de la commande.</param>
        /// <returns>La commande voulue.</returns>
        [HttpGet("{commandId}")]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(CommandDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<CommandDetail>> GetCommand(Guid commandId)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommand being awakened to process request...");
            try
            {
                var command = await _commandManager.FindAsync(commandId);

                if (command == null)
                {
                    return NotFound();
                }

                return Ok(command);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommand->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Obtient la liste des commandes.
        /// </summary>
        /// <param name="searchRequest">Les options de recherche.</param>
        /// <returns>La liste des commandes.</returns>
        [HttpPost]
        [Authorize(Roles = employeeProviderPersonRole)]
        [ProducesResponseType(typeof(DefaultSearchResults<CommandItem>), 200)]
        public async Task<ActionResult<DefaultSearchResults<CommandItem>>> GetCommandList([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetCommandList being awakened to process request...");
            try
            {
                var commandList = _commandManager.GetCommandListAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Filters);
                return Ok(commandList);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.GetCommandList->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime une commande.
        /// </summary>
        /// <param name="id">L'id de la commande à supprimer.</param>
        /// <returns>La commande supprimée.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = employeePersonRole)]
        [ProducesResponseType(typeof(Command), 200)]
        [ProducesResponseType(typeof(void), 404)]
        public async Task<ActionResult<Command>> DeleteCommand(Guid id)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.DeleteCommand being awakened to process request...");
            try
            {
                var command = await _commandManager.FindAsync(id);

                if (command == null)
                {
                    return NotFound();
                }

                var result = await _commandManager.DeleteAsync(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.DeleteCommand->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion

        #region Basket

        /// <summary>
        /// Ajoute un plat au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> AddDishSelection([FromBody] AddSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.AddDishSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.AddDishSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.AddDishSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un plat dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> UpdateDishSelection([FromBody] UpdateSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateDishSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.UpdateDishSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateDishSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un plat du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> RemoveDishSelection([FromBody] RemoveSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RemoveDishSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.RemoveDishSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RemoveDishSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Ajoute un produit au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> AddProductSelection([FromBody] AddSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.AddProductSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.AddProductSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.AddProductSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un produit dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> UpdateProductSelection([FromBody] UpdateSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateProductSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.UpdateProductSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateProductSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un produit du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> RemoveProductSelection([FromBody] RemoveSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RemoveProductSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.RemoveProductSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RemoveProductSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Ajoute un outil au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> AddToolSelection([FromBody] AddSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.AddToolSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.AddToolSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.AddToolSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Modifie un outil dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> UpdateToolSelection([FromBody] UpdateSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.UpdateToolSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.UpdateToolSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.UpdateToolSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un outil du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> RemoveToolSelection([FromBody] RemoveSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RemoveToolSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.RemoveToolSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RemoveToolSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Ajoute un ingrédient à un plat du panier.
        /// </summary>
        /// <param name="request">La requête de d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> AddDishIngredientSelection([FromBody] AddIngredientSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.AddDishIngredientSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.AddDishIngredientSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.AddDishIngredientSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        /// <summary>
        /// Supprime un ingrédient d'un plat du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        [HttpPatch]
        [Authorize(Roles = connectedRole)]
        [ProducesResponseType(typeof(BasketDetail), 200)]
        [ProducesResponseType(typeof(void), 401)]
        public async Task<ActionResult<BasketDetail>> RemoveDishIngredientSelection([FromBody] RemoveIngredientSelectionRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RemoveDishIngredientSelection being awakened to process request...");
            try
            {
                var basket = await _basketManager.RemoveDishIngredientSelectionAsync(request);
                return Ok(basket);
            }
            catch (Exception e)
            {
                LogProvider.CurrentDefaultLogger.Fatal(e, $"{this.GetType().Name}.RemoveDishIngredientSelection->Exception: {e.GetType()}, {e.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        #endregion
    }
}