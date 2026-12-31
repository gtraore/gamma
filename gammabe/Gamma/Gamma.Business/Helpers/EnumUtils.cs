using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Helpers
{
    public class EnumUtils
    {
        public static string GetNameOfGroupStatus(GroupStatus status)
        {
            switch (status)
            {
                case GroupStatus.Active: return "Actif";
                case GroupStatus.Inactive: return "Inactif";
                case GroupStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }
        public static string GetNameOfCommunityStatus(CommunityStatus status)
        {
            switch (status)
            {
                case CommunityStatus.Active: return "Actif";
                case CommunityStatus.Inactive: return "Inactif";
                case CommunityStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }
        public static string GetNameOfContractStatus(ContractStatus status)
        {
            switch (status)
            {
                case ContractStatus.Active: return "Actif";
                case ContractStatus.Inactive: return "Inactif";
                case ContractStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }
        public static string GetNameOfEventStatus(EventStatus status)
        {
            switch (status)
            {
                case EventStatus.Active: return "Actif";
                case EventStatus.Inactive: return "Inactif";
                case EventStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfCommentStatus(CommentStatus status)
        {
            switch (status)
            {
                case CommentStatus.Active: return "Actif";
                case CommentStatus.Inactive: return "Inactif";
                case CommentStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfResponseStatus(ResponseStatus status)
        {
            switch (status)
            {
                case ResponseStatus.Active: return "Actif";
                case ResponseStatus.Inactive: return "Inactif";
                case ResponseStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfConversationStatus(PersonConversationStatus status)
        {
            switch (status)
            {
                case PersonConversationStatus.Active: return "Actif";
                case PersonConversationStatus.Inactive: return "Inactif";
                case PersonConversationStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfConversationStatus(GroupConversationStatus status)
        {
            switch (status)
            {
                case GroupConversationStatus.Active: return "Actif";
                case GroupConversationStatus.Inactive: return "Inactif";
                case GroupConversationStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfConversationStatus(CommunityConversationStatus status)
        {
            switch (status)
            {
                case CommunityConversationStatus.Active: return "Actif";
                case CommunityConversationStatus.Inactive: return "Inactif";
                case CommunityConversationStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfMessageStatus(MessageStatus status)
        {
            switch (status)
            {
                case MessageStatus.Active: return "Actif";
                case MessageStatus.Inactive: return "Inactif";
                case MessageStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfPublicationStatus(PublicationStatus status)
        {
            switch (status)
            {
                case PublicationStatus.Active: return "Actif";
                case PublicationStatus.Inactive: return "Inactif";
                case PublicationStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfCitizenStatus(CitizenStatus status)
        {
            switch (status)
            {
                case CitizenStatus.Active: return "Actif";
                case CitizenStatus.Inactive: return "Inactif";
                case CitizenStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfContractLevelStatus(ContractLevelStatus status)
        {
            switch (status)
            {
                case ContractLevelStatus.Active: return "Actif";
                case ContractLevelStatus.Inactive: return "Inactif";
                case ContractLevelStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfNeedLevelStatus(NeedLevelStatus status)
        {
            switch (status)
            {
                case NeedLevelStatus.Active: return "Actif";
                case NeedLevelStatus.Inactive: return "Inactif";
                case NeedLevelStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfParticipationStatus(ParticipationStatus status)
        {
            switch (status)
            {
                case ParticipationStatus.Active: return "Actif";
                case ParticipationStatus.Inactive: return "Inactif";
                case ParticipationStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfPhotoStatus(PhotoStatus status)
        {
            switch (status)
            {
                case PhotoStatus.Active: return "Actif";
                case PhotoStatus.Inactive: return "Inactif";
                case PhotoStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfRevisionStatus(RevisionStatus status)
        {
            switch (status)
            {
                case RevisionStatus.Active: return "Actif";
                case RevisionStatus.Inactive: return "Inactif";
                case RevisionStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfVideoStatus(VideoStatus status)
        {
            switch (status)
            {
                case VideoStatus.Active: return "Actif";
                case VideoStatus.Inactive: return "Inactif";
                case VideoStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfCountryStatus(CountryStatus status)
        {
            switch (status)
            {
                case CountryStatus.Active: return "Actif";
                case CountryStatus.Inactive: return "Inactif";
                case CountryStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfNeedProcessStatus(NeedProcessStatus status)
        {
            switch (status)
            {
                case NeedProcessStatus.Active: return "Actif";
                case NeedProcessStatus.Inactive: return "Inactif";
                case NeedProcessStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfVoteStatus(VoteStatus status)
        {
            switch (status)
            {
                case VoteStatus.Active: return "Actif";
                case VoteStatus.Inactive: return "Inactif";
                case VoteStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfBasketStatus(BasketStatus status)
        {
            switch (status)
            {
                case BasketStatus.Empty: return "Vide";
                case BasketStatus.NotEmpty: return "Non vide";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfCommandStatus(CommandStatus status)
        {
            switch (status)
            {
                case CommandStatus.Created: return "Créée";
                case CommandStatus.ProviderNotified: return "Fournisseur notifié";
                case CommandStatus.Started: return "Commencée";
                case CommandStatus.Ready: return "Prête";
                case CommandStatus.OnTheWay: return "En route";
                case CommandStatus.Completed: return "Complétée";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfDishStatus(DishStatus status)
        {
            switch (status)
            {
                case DishStatus.Active: return "Actif";
                case DishStatus.Inactive: return "Inactif";
                case DishStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfIngredientStatus(IngredientStatus status)
        {
            switch (status)
            {
                case IngredientStatus.Active: return "Actif";
                case IngredientStatus.Inactive: return "Inactif";
                case IngredientStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfMenuStatus(MenuStatus status)
        {
            switch (status)
            {
                case MenuStatus.Active: return "Actif";
                case MenuStatus.Inactive: return "Inactif";
                case MenuStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfProductStatus(ProductStatus status)
        {
            switch (status)
            {
                case ProductStatus.Active: return "Actif";
                case ProductStatus.Inactive: return "Inactif";
                case ProductStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfPromotionStatus(PromotionStatus status)
        {
            switch (status)
            {
                case PromotionStatus.Active: return "Actif";
                case PromotionStatus.Inactive: return "Inactif";
                case PromotionStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfTemplateStatus(TemplateStatus status)
        {
            switch (status)
            {
                case TemplateStatus.Active: return "Actif";
                case TemplateStatus.Inactive: return "Inactif";
                case TemplateStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfToolStatus(ToolStatus status)
        {
            switch (status)
            {
                case ToolStatus.Active: return "Actif";
                case ToolStatus.Inactive: return "Inactif";
                case ToolStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfUserStatus(UserStatus status)
        {
            switch (status)
            {
                case UserStatus.Active: return "Actif";
                case UserStatus.Inactive: return "Inactif";
                case UserStatus.Unregistered: return "Non enregistré";
                case UserStatus.Deleted: return "Supprimé";
                default: return "Inconnu";
            }
        }




        public static string GetNameOfProcessOption(CommandProcessOption option)
        {
            switch (option)
            {
                case CommandProcessOption.PickUp: return "Emporter";
                case CommandProcessOption.Delivery: return "Livraison";
                case CommandProcessOption.PickUpDelivery: return "Livraison et emporter";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfMeasureUnit(MeasureUnit unit)
        {
            switch (unit)
            {
                case MeasureUnit.Quantity: return "Quantité";
                case MeasureUnit.Weight: return "Poids";
                case MeasureUnit.Size: return "Taille";
                case MeasureUnit.Volume: return "Volume";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfPromotionType(PromotionType type)
        {
            switch (type)
            {
                case PromotionType.Amount: return "Montant";
                case PromotionType.Rate: return "Pourcentage";
                case PromotionType.Quantity: return "Quantité";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfReactionType(ReactionType type)
        {
            switch (type)
            {
                case ReactionType.Like: return "Aime";
                case ReactionType.Love: return "Adore";
                case ReactionType.Haha: return "Amusé";
                case ReactionType.Wow: return "Surpris";
                case ReactionType.Care: return "Solidaire";
                case ReactionType.Sad: return "Triste";
                case ReactionType.Angry: return "Colère";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfShareType(ShareType type)
        {
            switch (type)
            {
                case ShareType.Public: return "Publique";
                case ShareType.Linked: return "Connection";
                case ShareType.Selected: return "Sélection";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfDelivrerType(DelivrerType type)
        {
            switch (type)
            {
                case DelivrerType.Bike: return "Vélo";
                case DelivrerType.Motorbike: return "Moto";
                case DelivrerType.TricycleCargo: return "Cargo tricycle";
                case DelivrerType.Car: return "Automobile";
                case DelivrerType.Truck: return "Camion";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfPublicationVisibility(PublicationVisibility visibility)
        {
            switch (visibility)
            {
                case PublicationVisibility.Public: return "Publique";
                case PublicationVisibility.Linked: return "Connection";
                case PublicationVisibility.Selected: return "Sélection";
                default: return "Inconnu";
            }
        }

        public static string GetNameOfCommunityVisibility(CommunityVisibility visibility)
        {
            switch (visibility)
            {
                case CommunityVisibility.Public: return "Publique";
                case CommunityVisibility.Linked: return "Connection";
                case CommunityVisibility.Selected: return "Sélection";
                default: return "Inconnu";
            }
        }

        public static PublicationVisibility GetPublicationVisibilityEquivalence(ShareType type)
        {
            switch (type)
            {
                case ShareType.Public: return PublicationVisibility.Public;
                case ShareType.Linked: return PublicationVisibility.Linked;
                case ShareType.Selected: return PublicationVisibility.Selected;
                default: return default(int);
            }
        }
    }
}
