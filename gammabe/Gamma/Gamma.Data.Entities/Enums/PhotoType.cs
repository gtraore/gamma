using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum PhotoType
    {
        [Description("Provider")]
        Provider = 1,
        [Description("Ingredient")]
        Ingredient = 2,
        [Description("Dish")]
        Dish = 3,
        [Description("Product")]
        Product = 4,
        [Description("Tool")]
        Tool = 5,
        [Description("Promotion")]
        Promotion = 6
    }
}
