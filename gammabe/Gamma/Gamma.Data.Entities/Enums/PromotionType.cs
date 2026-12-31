using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum PromotionType
    {
        [Description("Amount")]
        Amount = 1,
        [Description("Rate")]
        Rate = 2,
        [Description("Quantity")]
        Quantity = 3
    }
}
