using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum ArticleType
    {
        [Description("Dish")]
        Dish = 1,
        [Description("Product")]
        Product = 2,
        [Description("Tool")]
        Tool = 3
    }
}
