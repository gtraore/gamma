using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum VideoReferenceType
    {
        [Description("Group")]
        Group = 1,
        [Description("Person")]
        Person = 2,
        [Description("Provider")]
        Provider = 3,
        [Description("Contract")]
        Contract = 4,
        [Description("Event")]
        Event = 5,
        [Description("UserMessage")]
        UserMessage = 6,
        [Description("GroupMessage")]
        GroupMessage = 7,
        [Description("Menu")]
        Menu = 8,
        [Description("Dish")]
        Dish = 9,
        [Description("Product")]
        Product = 10,
        [Description("Tool")]
        Tool = 11,
        [Description("Promotion")]
        Promotion = 12,
        [Description("Community")]
        Community = 13
    }
}
