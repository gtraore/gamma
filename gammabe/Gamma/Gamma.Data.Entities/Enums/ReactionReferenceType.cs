using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum ReactionReferenceType
    {
        [Description("GroupMessage")]
        GroupMessage = 1,
        [Description("UserMessage")]
        UserMessage = 2,
        [Description("VideoResponse")]
        VideoResponse = 3,
        [Description("PhotoResponse")]
        PhotoResponse = 4,
        [Description("CommunityPublicationResponse")]
        CommunityPublicationResponse = 5,
        [Description("UserPublicationResponse")]
        UserPublicationResponse = 6,
        [Description("PromotionResponse")]
        PromotionResponse = 7,
        [Description("ToolResponse")]
        ToolResponse = 8,
        [Description("ProductResponse")]
        ProductResponse = 9,
        [Description("DishResponse")]
        DishResponse = 10,
        [Description("MenuResponse")]
        MenuResponse = 11,
        [Description("EventResponse")]
        EventResponse = 12,
        [Description("RevisionResponse")]
        RevisionResponse = 13,
        [Description("ContractResponse")]
        ContractResponse = 14,
        [Description("VideoComment")]
        VideoComment = 15,
        [Description("PhotoComment")]
        PhotoComment = 16,
        [Description("CommunityPublicationComment")]
        CommunityPublicationComment = 17,
        [Description("UserPublicationComment")]
        UserPublicationComment = 18,
        [Description("PromotionComment")]
        PromotionComment = 19,
        [Description("ToolComment")]
        ToolComment = 20,
        [Description("ProductComment")]
        ProductComment = 21,
        [Description("DishComment")]
        DishComment = 22,
        [Description("MenuComment")]
        MenuComment = 23,
        [Description("EventComment")]
        EventComment = 24,
        [Description("RevisionComment")]
        RevisionComment = 25,
        [Description("ContractComment")]
        ContractComment = 26
    }
}
