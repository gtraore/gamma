using Gamma.Data.Entities.Config;

namespace Gamma.Data.Contracts
{
    /// <summary>
    /// Interface de la classe UnitOfWork.
    /// </summary>
    public interface IApplicationUnitOfWork
    {
        /// <summary>
        /// Obtient la source donnée des utilisateurs.
        /// </summary>
        IUserStore UserStore { get; }

        /// <summary>
        /// Obtient la source donnée des employés.
        /// </summary>
        IEmployeeStore EmployeeStore { get; }

        /// <summary>
        /// Obtient la source donnée des livreurs.
        /// </summary>
        IDelivrerStore DelivrerStore { get; }

        /// <summary>
        /// Obtient la source donnée des fournisseurs.
        /// </summary>
        IProviderStore ProviderStore { get; }

        /// <summary>
        /// Obtient la source donnée des personnes.
        /// </summary>
        IPersonStore PersonStore { get; }

        /// <summary>
        /// Obtient la source donnée des cercles.
        /// </summary>
        ICircleStore CircleStore { get; }

        /// <summary>
        /// Obtient la source de données des templates.
        /// </summary>
        ITemplateStore TemplateStore { get; }

        /// <summary>
        /// Obtient la source de données des communications.
        /// </summary>
        ICommunicationStore CommunicationStore { get; }

        /// <summary>
        /// Obtient la source de données des types de menu.
        /// </summary>
        IMenuTypeStore MenuTypeStore { get; }

        /// <summary>
        /// Obtient la source de données des menus.
        /// </summary>
        IMenuStore MenuStore { get; }

        /// <summary>
        /// Obtient la source de données des catégories de plat.
        /// </summary>
        IDishCategoryStore DishCategoryStore { get; }

        /// <summary>
        /// Obtient la source de données des plats.
        /// </summary>
        IDishStore DishStore { get; }

        /// <summary>
        /// Obtient la source de données des ingrédients.
        /// </summary>
        IIngredientStore IngredientStore { get; }

        /// <summary>
        /// Obtient la source de données des catégories de produit.
        /// </summary>
        IProductCategoryStore ProductCategoryStore { get; }

        /// <summary>
        /// Obtient la source de données des produits.
        /// </summary>
        IProductStore ProductStore { get; }

        /// <summary>
        /// Obtient la source de données des catégories d'outil.
        /// </summary>
        IToolCategoryStore ToolCategoryStore { get; }

        /// <summary>
        /// Obtient la source de données des outils.
        /// </summary>
        IToolStore ToolStore { get; }

        /// <summary>
        /// Obtient la source de données des promotions.
        /// </summary>
        IPromotionStore PromotionStore { get; }

        /// <summary>
        /// Obtient la source de données des paniers.
        /// </summary>
        IBasketStore BasketStore { get; }

        /// <summary>
        /// Obtient la source de données des commandes.
        /// </summary>
        ICommandStore CommandStore { get; }

        /// <summary>
        /// Obtient la source de données des relations entre plat et ingrédient.
        /// </summary>
        IDishIngredientStore DishIngredientStore { get; }

        /// <summary>
        /// Obtient la source de données des sélections de plat.
        /// </summary>
        IDishSelectionStore DishSelectionStore { get; }

        /// <summary>
        /// Obtient la source de données des sélections des ingrédients de plat.
        /// </summary>
        IDishIngredientSelectionStore DishIngredientSelectionStore { get; }

        /// <summary>
        /// Obtient la source de données des sélections de produit.
        /// </summary>
        IProductSelectionStore ProductSelectionStore { get; }

        /// <summary>
        /// Obtient la source de données des sélections d'outil.
        /// </summary>
        IToolSelectionStore ToolSelectionStore { get; }

        /// <summary>
        /// Obtient la source de données des transactions.
        /// </summary>
        ITransactionStore TransactionStore { get; }

        /// <summary>
        /// Obtient la source de données des groupes.
        /// </summary>
        IGroupStore GroupStore { get; }

        /// <summary>
        /// Obtient la source de données des adhésions.
        /// </summary>
        IMembershipStore MembershipStore { get; }

        /// <summary>
        /// Obtient la source de données des pays.
        /// </summary>
        ICountryStore CountryStore { get; }

        /// <summary>
        /// Obtient la source de données des citoyens.
        /// </summary>
        ICitizenStore CitizenStore { get; }

        /// <summary>
        /// Obtient la source de données des citoyennetés.
        /// </summary>
        ICitizenshipStore CitizenshipStore { get; }

        /// <summary>
        /// Obtient la source de données des niveausx de contrat.
        /// </summary>
        IContractLevelStore ContractLevelStore { get; }

        /// <summary>
        /// Obtient la source de données des niveaux de besoin.
        /// </summary>
        INeedLevelStore NeedLevelStore { get; }

        /// <summary>
        /// Obtient la source de données des groupes de processus.
        /// </summary>
        INeedProcessStore NeedProcessStore { get; }

        /// <summary>
        /// Obtient la source de données des contrats.
        /// </summary>
        IContractStore ContractStore { get; }

        /// <summary>
        /// Obtient la source de données des révisions.
        /// </summary>
        IRevisionStore RevisionStore { get; }

        /// <summary>
        /// Obtient la source de données des votes.
        /// </summary>
        IVoteStore VoteStore { get; }

        /// <summary>
        /// Obtient la source de données des événements.
        /// </summary>
        IEventStore EventStore { get; }

        /// <summary>
        /// Obtient la source de données des participations.
        /// </summary>
        IParticipationStore ParticipationStore { get; }

        /// <summary>
        /// Obtient la source de données des communautés.
        /// </summary>
        ICommunityStore CommunityStore { get; }

        /// <summary>
        /// Obtient la source de données de la visibilité des communautés.
        /// </summary>
        ICommunityVisibilityStore CommunityVisibilityStore { get; }

        /// <summary>
        /// Obtient la source de données des administrations.
        /// </summary>
        ICommunityAdministrationStore CommunityAdministrationStore { get; }

        /// <summary>
        /// Obtient la source de données des jonctions.
        /// </summary>
        IJonctionStore JonctionStore { get; }

        /// <summary>
        /// Obtient la source de données des publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationStore UserPublicationStore { get; }

        /// <summary>
        /// Obtient la source de données de la visibilité des publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationVisibilityStore UserPublicationVisibilityStore { get; }

        /// <summary>
        /// Obtient la source de données des publications sur les groupes.
        /// </summary>
        ICommunityPublicationStore CommunityPublicationStore { get; }

        /// <summary>
        /// Obtient la source de données des photos.
        /// </summary>
        IPhotoStore PhotoStore { get; }

        /// <summary>
        /// Obtient la source de données des vidéos.
        /// </summary>
        IVideoStore VideoStore { get; }

        /// <summary>
        /// Obtient la source de données des conversations entre personnes.
        /// </summary>
        IPersonConversationStore PersonConversationStore { get; }

        /// <summary>
        /// Obtient la source de données des messages destinés aux utilisateurs.
        /// </summary>
        IUserMessageStore UserMessageStore { get; }

        /// <summary>
        /// Obtient la source de données des conversations de groupe.
        /// </summary>
        IGroupConversationStore GroupConversationStore { get; }

        /// <summary>
        /// Obtient la source de données des messages destinés aux groupes.
        /// </summary>
        IGroupMessageStore GroupMessageStore { get; }

        /// <summary>
        /// Obtient la source de données des conversations avec les communautés.
        /// </summary>
        ICommunityConversationStore CommunityConversationStore { get; }

        /// <summary>
        /// Obtient la source de données des messages destinés aux communautés.
        /// </summary>
        ICommunityMessageStore CommunityMessageStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les contrats.
        /// </summary>
        IContractCommentStore ContractCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les révisions.
        /// </summary>
        IRevisionCommentStore RevisionCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les événements.
        /// </summary>
        IEventCommentStore EventCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les menus.
        /// </summary>
        IMenuCommentStore MenuCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les plats.
        /// </summary>
        IDishCommentStore DishCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les produits.
        /// </summary>
        IProductCommentStore ProductCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les outils.
        /// </summary>
        IToolCommentStore ToolCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les promotions.
        /// </summary>
        IPromotionCommentStore PromotionCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationCommentStore UserPublicationCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les publications sur les groupes.
        /// </summary>
        ICommunityPublicationCommentStore CommunityPublicationCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les photos.
        /// </summary>
        IPhotoCommentStore PhotoCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des commentaires sur les vidéos.
        /// </summary>
        IVideoCommentStore VideoCommentStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les contrats.
        /// </summary>
        IContractResponseStore ContractResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les révisions.
        /// </summary>
        IRevisionResponseStore RevisionResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les événements.
        /// </summary>
        IEventResponseStore EventResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les menus.
        /// </summary>
        IMenuResponseStore MenuResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les plats.
        /// </summary>
        IDishResponseStore DishResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les produits.
        /// </summary>
        IProductResponseStore ProductResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les outils.
        /// </summary>
        IToolResponseStore ToolResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les promotions.
        /// </summary>
        IPromotionResponseStore PromotionResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationResponseStore UserPublicationResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les publications sur les groupes.
        /// </summary>
        ICommunityPublicationResponseStore CommunityPublicationResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les photos.
        /// </summary>
        IPhotoResponseStore PhotoResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réponses sur les vidéos.
        /// </summary>
        IVideoResponseStore VideoResponseStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les contrats.
        /// </summary>
        IContractReactionStore ContractReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les révisions.
        /// </summary>
        IRevisionReactionStore RevisionReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les événements.
        /// </summary>
        IEventReactionStore EventReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les menus.
        /// </summary>
        IMenuReactionStore MenuReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les plats.
        /// </summary>
        IDishReactionStore DishReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les produits.
        /// </summary>
        IProductReactionStore ProductReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les outils.
        /// </summary>
        IToolReactionStore ToolReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les promotions.
        /// </summary>
        IPromotionReactionStore PromotionReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationReactionStore UserPublicationReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les publications sur les groupes.
        /// </summary>
        ICommunityPublicationReactionStore CommunityPublicationReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les photos.
        /// </summary>
        IPhotoReactionStore PhotoReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les vidéos.
        /// </summary>
        IVideoReactionStore VideoReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des contrats.
        /// </summary>
        IContractShareStore ContractShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des révisions.
        /// </summary>
        IRevisionShareStore RevisionShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des événements.
        /// </summary>
        IEventShareStore EventShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des menus.
        /// </summary>
        IMenuShareStore MenuShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des plats.
        /// </summary>
        IDishShareStore DishShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des produits.
        /// </summary>
        IProductShareStore ProductShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des outils.
        /// </summary>
        IToolShareStore ToolShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des promotions.
        /// </summary>
        IPromotionShareStore PromotionShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des publications sur les profils utilisateur.
        /// </summary>
        IUserPublicationShareStore UserPublicationShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des publications sur les groupes.
        /// </summary>
        ICommunityPublicationShareStore CommunityPublicationShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des photos.
        /// </summary>
        IPhotoShareStore PhotoShareStore { get; }

        /// <summary>
        /// Obtient la source de données des partages des vidéos.
        /// </summary>
        IVideoShareStore VideoShareStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les messages.
        /// </summary>
        IMessageReactionStore MessageReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les commentaires.
        /// </summary>
        ICommentReactionStore CommentReactionStore { get; }

        /// <summary>
        /// Obtient la source de données des réactions sur les réponses.
        /// </summary>
        IResponseReactionStore ResponseReactionStore { get; }

        /// <summary>
        /// Obtient la client Orange.
        /// </summary>
        IOrangeSMSClient OrangeSMSClient { get; }

        /// <summary>
        /// Obtient la configuration des Email
        /// </summary>
        MailConfig MailConfig { get; }

        /// <summary>
        /// Obtient la configuration des SMS
        /// </summary>
        SMSConfig SMSConfig { get; }
    }
}
