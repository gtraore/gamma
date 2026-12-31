using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum InteractionReferenceType
    {
        [Description("Contract")]
        Contract = 1,
        [Description("Revision")]
        Revision = 2,
        [Description("Event")]
        Event = 3,
        [Description("Menu")]
        Menu = 4,
        [Description("Dish")]
        Dish = 5,
        [Description("Product")]
        Product = 6,
        [Description("Tool")]
        Tool = 7,
        [Description("Promotion")]
        Promotion = 8,
        [Description("UserPublication")]
        UserPublication = 9,
        [Description("CommunityPublication")]
        CommunityPublication = 10,
        [Description("Photo")]
        Photo = 11,
        [Description("Video")]
        Video = 12,
        [Description("Message")]
        Message = 13,
        [Description("Comment")]
        Comment = 14,
        [Description("Response")]
        Response = 15
    }
}
