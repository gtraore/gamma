using Microsoft.Extensions.Configuration;
using Gamma.Data.Clients;
using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities.Config;
using Gamma.Data.Stores;

namespace Gamma.Data
{
    public class ApplicationUnitOfWork : IApplicationUnitOfWork
    {
        public IUserStore UserStore { get; private set; }
        public IEmployeeStore EmployeeStore { get; private set; }
        public IDelivrerStore DelivrerStore { get; private set; }
        public IProviderStore ProviderStore { get; private set; }
        public IPersonStore PersonStore { get; private set; }
        public ICircleStore CircleStore { get; private set; }
        public ITemplateStore TemplateStore { get; private set; }
        public ICommunicationStore CommunicationStore { get; private set; }
        public IMenuTypeStore MenuTypeStore { get; private set; }
        public IMenuStore MenuStore { get; private set; }
        public IDishCategoryStore DishCategoryStore { get; private set; }
        public IDishStore DishStore { get; private set; }
        public IIngredientStore IngredientStore { get; private set; }
        public IProductCategoryStore ProductCategoryStore { get; private set; }
        public IProductStore ProductStore { get; private set; }
        public IToolCategoryStore ToolCategoryStore { get; private set; }
        public IToolStore ToolStore { get; private set; }
        public IPromotionStore PromotionStore { get; private set; }
        public IBasketStore BasketStore { get; private set; }
        public ICommandStore CommandStore { get; private set; }
        public IDishIngredientStore DishIngredientStore { get; private set; }
        public IDishSelectionStore DishSelectionStore { get; private set; }
        public IDishIngredientSelectionStore DishIngredientSelectionStore { get; private set; }
        public IProductSelectionStore ProductSelectionStore { get; private set; }
        public IToolSelectionStore ToolSelectionStore { get; private set; }
        public ITransactionStore TransactionStore { get; private set; }
        public IGroupStore GroupStore { get; private set; }
        public IMembershipStore MembershipStore { get; private set; }
        public ICountryStore CountryStore { get; private set; }
        public ICitizenStore CitizenStore { get; private set; }
        public ICitizenshipStore CitizenshipStore { get; private set; }
        public IContractLevelStore ContractLevelStore { get; private set; }
        public INeedLevelStore NeedLevelStore { get; private set; }
        public INeedProcessStore NeedProcessStore { get; private set; }
        public IContractStore ContractStore { get; private set; }
        public IRevisionStore RevisionStore { get; private set; }
        public IVoteStore VoteStore { get; private set; }
        public IEventStore EventStore { get; private set; }
        public IParticipationStore ParticipationStore { get; private set; }
        public ICommunityStore CommunityStore { get; private set; }
        public ICommunityVisibilityStore CommunityVisibilityStore { get; private set; }
        public ICommunityAdministrationStore CommunityAdministrationStore { get; private set; }
        public IJonctionStore JonctionStore { get; private set; }
        public IUserPublicationStore UserPublicationStore { get; private set; }
        public IUserPublicationVisibilityStore UserPublicationVisibilityStore { get; private set; }
        public ICommunityPublicationStore CommunityPublicationStore { get; private set; }
        public IPhotoStore PhotoStore { get; private set; }
        public IVideoStore VideoStore { get; private set; }
        public IPersonConversationStore PersonConversationStore { get; private set; }
        public IUserMessageStore UserMessageStore { get; private set; }
        public IGroupConversationStore GroupConversationStore { get; private set; }
        public IGroupMessageStore GroupMessageStore { get; private set; }
        public ICommunityConversationStore CommunityConversationStore { get; private set; }
        public ICommunityMessageStore CommunityMessageStore { get; private set; }
        public IContractCommentStore ContractCommentStore { get; private set; }
        public IRevisionCommentStore RevisionCommentStore { get; private set; }
        public IEventCommentStore EventCommentStore { get; private set; }
        public IMenuCommentStore MenuCommentStore { get; private set; }
        public IDishCommentStore DishCommentStore { get; private set; }
        public IProductCommentStore ProductCommentStore { get; private set; }
        public IToolCommentStore ToolCommentStore { get; private set; }
        public IPromotionCommentStore PromotionCommentStore { get; private set; }
        public IUserPublicationCommentStore UserPublicationCommentStore { get; private set; }
        public ICommunityPublicationCommentStore CommunityPublicationCommentStore { get; private set; }
        public IPhotoCommentStore PhotoCommentStore { get; private set; }
        public IVideoCommentStore VideoCommentStore { get; private set; }
        public IContractResponseStore ContractResponseStore { get; private set; }
        public IRevisionResponseStore RevisionResponseStore { get; private set; }
        public IEventResponseStore EventResponseStore { get; private set; }
        public IMenuResponseStore MenuResponseStore { get; private set; }
        public IDishResponseStore DishResponseStore { get; private set; }
        public IProductResponseStore ProductResponseStore { get; private set; }
        public IToolResponseStore ToolResponseStore { get; private set; }
        public IPromotionResponseStore PromotionResponseStore { get; private set; }
        public IUserPublicationResponseStore UserPublicationResponseStore { get; private set; }
        public ICommunityPublicationResponseStore CommunityPublicationResponseStore { get; private set; }
        public IPhotoResponseStore PhotoResponseStore { get; private set; }
        public IVideoResponseStore VideoResponseStore { get; private set; }
        public IContractReactionStore ContractReactionStore { get; private set; }
        public IRevisionReactionStore RevisionReactionStore { get; private set; }
        public IEventReactionStore EventReactionStore { get; private set; }
        public IMenuReactionStore MenuReactionStore { get; private set; }
        public IDishReactionStore DishReactionStore { get; private set; }
        public IProductReactionStore ProductReactionStore { get; private set; }
        public IToolReactionStore ToolReactionStore { get; private set; }
        public IPromotionReactionStore PromotionReactionStore { get; private set; }
        public IUserPublicationReactionStore UserPublicationReactionStore { get; private set; }
        public ICommunityPublicationReactionStore CommunityPublicationReactionStore { get; private set; }
        public IPhotoReactionStore PhotoReactionStore { get; private set; }
        public IVideoReactionStore VideoReactionStore { get; private set; }
        public IContractShareStore ContractShareStore { get; private set; }
        public IRevisionShareStore RevisionShareStore { get; private set; }
        public IEventShareStore EventShareStore { get; private set; }
        public IMenuShareStore MenuShareStore { get; private set; }
        public IDishShareStore DishShareStore { get; private set; }
        public IProductShareStore ProductShareStore { get; private set; }
        public IToolShareStore ToolShareStore { get; private set; }
        public IPromotionShareStore PromotionShareStore { get; private set; }
        public IUserPublicationShareStore UserPublicationShareStore { get; private set; }
        public ICommunityPublicationShareStore CommunityPublicationShareStore { get; private set; }
        public IPhotoShareStore PhotoShareStore { get; private set; }
        public IVideoShareStore VideoShareStore { get; private set; }
        public IMessageReactionStore MessageReactionStore { get; private set; }
        public ICommentReactionStore CommentReactionStore { get; private set; }
        public IResponseReactionStore ResponseReactionStore { get; private set; }
        public IOrangeSMSClient OrangeSMSClient { get; private set; }
        public MailConfig MailConfig { get; private set; }
        public SMSConfig SMSConfig { get; private set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ApplicationUnitOfWork"/>.
        /// </summary>
        /// <param name="config">Configurations du système.</param><<<<<<< HEAD
        public ApplicationUnitOfWork(GammaContext gammaContext, IConfigurationRoot config)
        {
            UserStore = new UserStore(gammaContext);
            EmployeeStore = new EmployeeStore(gammaContext);
            DelivrerStore = new DelivrerStore(gammaContext);
            ProviderStore = new ProviderStore(gammaContext);
            PersonStore = new PersonStore(gammaContext);
            CircleStore = new CircleStore(gammaContext);
            TemplateStore = new TemplateStore(gammaContext);
            CommunicationStore = new CommunicationStore(gammaContext);
            MenuTypeStore = new MenuTypeStore(gammaContext);
            MenuStore = new MenuStore(gammaContext);
            DishCategoryStore = new DishCategoryStore(gammaContext);
            DishStore = new DishStore(gammaContext);
            IngredientStore = new IngredientStore(gammaContext);
            ProductCategoryStore = new ProductCategoryStore(gammaContext);
            ProductStore = new ProductStore(gammaContext);
            ToolCategoryStore = new ToolCategoryStore(gammaContext);
            ToolStore = new ToolStore(gammaContext);
            PromotionStore = new PromotionStore(gammaContext);
            BasketStore = new BasketStore(gammaContext);
            CommandStore = new CommandStore(gammaContext);
            DishIngredientStore = new DishIngredientStore(gammaContext);
            DishSelectionStore = new DishSelectionStore(gammaContext);
            DishIngredientSelectionStore = new DishIngredientSelectionStore(gammaContext);
            ProductSelectionStore = new ProductSelectionStore(gammaContext);
            ToolSelectionStore = new ToolSelectionStore(gammaContext);
            TransactionStore = new TransactionStore(gammaContext);
            GroupStore = new GroupStore(gammaContext);
            MembershipStore = new MembershipStore(gammaContext);
            CountryStore = new CountryStore(gammaContext);
            CitizenStore = new CitizenStore(gammaContext);
            CitizenshipStore = new CitizenshipStore(gammaContext);
            ContractLevelStore = new ContractLevelStore(gammaContext);
            NeedLevelStore = new NeedLevelStore(gammaContext);
            NeedProcessStore = new NeedProcessStore(gammaContext);
            ContractStore = new ContractStore(gammaContext);
            RevisionStore = new RevisionStore(gammaContext);
            VoteStore = new VoteStore(gammaContext);
            EventStore = new EventStore(gammaContext);
            ParticipationStore = new ParticipationStore(gammaContext);
            CommunityStore = new CommunityStore(gammaContext);
            CommunityVisibilityStore = new CommunityVisibilityStore(gammaContext);
            CommunityAdministrationStore = new CommunityAdministrationStore(gammaContext);
            JonctionStore = new JonctionStore(gammaContext);
            UserPublicationStore = new UserPublicationStore(gammaContext);
            UserPublicationVisibilityStore = new UserPublicationVisibilityStore(gammaContext);
            CommunityPublicationStore = new CommunityPublicationStore(gammaContext);
            PhotoStore = new PhotoStore(gammaContext);
            VideoStore = new VideoStore(gammaContext);
            PersonConversationStore = new PersonConversationStore(gammaContext);
            UserMessageStore = new UserMessageStore(gammaContext);
            GroupConversationStore = new GroupConversationStore(gammaContext);
            GroupMessageStore = new GroupMessageStore(gammaContext);
            CommunityConversationStore = new CommunityConversationStore(gammaContext);
            CommunityMessageStore = new CommunityMessageStore(gammaContext);
            ContractCommentStore = new ContractCommentStore(gammaContext);
            RevisionCommentStore = new RevisionCommentStore(gammaContext);
            EventCommentStore = new EventCommentStore(gammaContext);
            MenuCommentStore = new MenuCommentStore(gammaContext);
            DishCommentStore = new DishCommentStore(gammaContext);
            ProductCommentStore = new ProductCommentStore(gammaContext);
            ToolCommentStore = new ToolCommentStore(gammaContext);
            PromotionCommentStore = new PromotionCommentStore(gammaContext);
            UserPublicationCommentStore = new UserPublicationCommentStore(gammaContext);
            CommunityPublicationCommentStore = new CommunityPublicationCommentStore(gammaContext);
            PhotoCommentStore = new PhotoCommentStore(gammaContext);
            VideoCommentStore = new VideoCommentStore(gammaContext);
            ContractResponseStore = new ContractResponseStore(gammaContext);
            RevisionResponseStore = new RevisionResponseStore(gammaContext);
            EventResponseStore = new EventResponseStore(gammaContext);
            MenuResponseStore = new MenuResponseStore(gammaContext);
            DishResponseStore = new DishResponseStore(gammaContext);
            ProductResponseStore = new ProductResponseStore(gammaContext);
            ToolResponseStore = new ToolResponseStore(gammaContext);
            PromotionResponseStore = new PromotionResponseStore(gammaContext);
            UserPublicationResponseStore = new UserPublicationResponseStore(gammaContext);
            CommunityPublicationResponseStore = new CommunityPublicationResponseStore(gammaContext);
            PhotoResponseStore = new PhotoResponseStore(gammaContext);
            VideoResponseStore = new VideoResponseStore(gammaContext);
            ContractReactionStore = new ContractReactionStore(gammaContext);
            RevisionReactionStore = new RevisionReactionStore(gammaContext);
            EventReactionStore = new EventReactionStore(gammaContext);
            MenuReactionStore = new MenuReactionStore(gammaContext);
            DishReactionStore = new DishReactionStore(gammaContext);
            ProductReactionStore = new ProductReactionStore(gammaContext);
            ToolReactionStore = new ToolReactionStore(gammaContext);
            PromotionReactionStore = new PromotionReactionStore(gammaContext);
            UserPublicationReactionStore = new UserPublicationReactionStore(gammaContext);
            CommunityPublicationReactionStore = new CommunityPublicationReactionStore(gammaContext);
            PhotoReactionStore = new PhotoReactionStore(gammaContext);
            VideoReactionStore = new VideoReactionStore(gammaContext);
            ContractShareStore = new ContractShareStore(gammaContext);
            RevisionShareStore = new RevisionShareStore(gammaContext);
            EventShareStore = new EventShareStore(gammaContext);
            MenuShareStore = new MenuShareStore(gammaContext);
            DishShareStore = new DishShareStore(gammaContext);
            ProductShareStore = new ProductShareStore(gammaContext);
            ToolShareStore = new ToolShareStore(gammaContext);
            PromotionShareStore = new PromotionShareStore(gammaContext);
            UserPublicationShareStore = new UserPublicationShareStore(gammaContext);
            CommunityPublicationShareStore = new CommunityPublicationShareStore(gammaContext);
            PhotoShareStore = new PhotoShareStore(gammaContext);
            VideoShareStore = new VideoShareStore(gammaContext);
            MessageReactionStore = new MessageReactionStore(gammaContext);
            CommentReactionStore = new CommentReactionStore(gammaContext);
            ResponseReactionStore = new ResponseReactionStore(gammaContext);

            MailConfig = new MailConfig
            {
                Host = config.GetSection("Mail")["Host"],
                Port = int.Parse(config.GetSection("Mail")["Port"]),
                UserName = config.GetSection("Mail")["UserName"],
                Password = config.GetSection("Mail")["Password"],
                Sender = config.GetSection("Mail")["Sender"]
            };

            SMSConfig = new SMSConfig
            {
                AuthUrl = config.GetSection("SMS")["AuthUrl"],
                APIUrl = config.GetSection("SMS")["APIUrl"],
                AccessToken = config.GetSection("SMS")["AccessToken"],
                Sender = int.Parse(config.GetSection("SMS")["Sender"])
            };

            OrangeSMSClient = new OrangeSMSClient(SMSConfig);
        }

        public void Commit()
        {
        }

        public void Rollback()
        {
        }
    }
}
