using Microsoft.Extensions.DependencyInjection;
using Gamma.Business.Clients;
using Gamma.Business.Contracts;

namespace Gamma.Business
{
    public static class Bootstrap
    {
        /// <summary>
        /// Inject 'Business Access Layer' Objects.
        /// </summary>
        /// <param name="services">The services.</param>
        public static void InjectBusinessAccessLayer(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUserManager), typeof(UserManager));
            services.AddScoped(typeof(IAuthenticationManager), typeof(AuthenticationManager));

            services.AddScoped(typeof(IEmployeeManager), typeof(EmployeeManager));
            services.AddScoped(typeof(IDelivrerManager), typeof(DelivrerManager));
            services.AddScoped(typeof(IProviderManager), typeof(ProviderManager));
            services.AddScoped(typeof(IPersonManager), typeof(PersonManager));

            services.AddScoped(typeof(ICommunicationManager), typeof(CommunicationManager));
            services.AddScoped(typeof(ITemplateManager), typeof(TemplateManager));

            services.AddScoped(typeof(IMenuTypeManager), typeof(MenuTypeManager));
            services.AddScoped(typeof(IMenuManager), typeof(MenuManager));
            services.AddScoped(typeof(IDishCategoryManager), typeof(DishCategoryManager));
            services.AddScoped(typeof(IDishManager), typeof(DishManager));
            services.AddScoped(typeof(IIngredientManager), typeof(IngredientManager));
            services.AddScoped(typeof(IProductCategoryManager), typeof(ProductCategoryManager));
            services.AddScoped(typeof(IProductManager), typeof(ProductManager));
            services.AddScoped(typeof(IToolCategoryManager), typeof(ToolCategoryManager));
            services.AddScoped(typeof(IToolManager), typeof(ToolManager));
            services.AddScoped(typeof(IPromotionManager), typeof(PromotionManager));
            services.AddScoped(typeof(IBasketManager), typeof(BasketManager));
            services.AddScoped(typeof(ICommandManager), typeof(CommandManager));

            services.AddScoped(typeof(IShareManager), typeof(ShareManager));
            services.AddScoped(typeof(IReactionManager), typeof(ReactionManager));
            services.AddScoped(typeof(IResponseManager), typeof(ResponseManager));
            services.AddScoped(typeof(ICommentManager), typeof(CommentManager));
            services.AddScoped(typeof(IMessageManager), typeof(MessageManager));
            services.AddScoped(typeof(IVideoManager), typeof(VideoManager));
            services.AddScoped(typeof(IPhotoManager), typeof(PhotoManager));
            services.AddScoped(typeof(IPublicationManager), typeof(PublicationManager));
            services.AddScoped(typeof(IParticipationManager), typeof(ParticipationManager));
            services.AddScoped(typeof(IEventManager), typeof(EventManager));
            services.AddScoped(typeof(IVoteManager), typeof(VoteManager));
            services.AddScoped(typeof(IRevisionManager), typeof(RevisionManager));
            services.AddScoped(typeof(IContractManager), typeof(ContractManager));
            services.AddScoped(typeof(INeedProcessManager), typeof(NeedProcessManager));
            services.AddScoped(typeof(INeedLevelManager), typeof(NeedLevelManager));
            services.AddScoped(typeof(IContractLevelManager), typeof(ContractLevelManager));
            services.AddScoped(typeof(ICitizenManager), typeof(CitizenManager));
            services.AddScoped(typeof(ICountryManager), typeof(CountryManager));
            services.AddScoped(typeof(IGroupManager), typeof(GroupManager));
            services.AddScoped(typeof(ICommunityManager), typeof(CommunityManager));

            services.AddScoped(typeof(IPaymentManager), typeof(PaymentManager));
            services.AddScoped(typeof(IOrangeMoneyClient), typeof(OrangeMoneyClient));
            services.AddSingleton(typeof(OrangeAccessToken), typeof(OrangeAccessToken));
        }
    }
}
