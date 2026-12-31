using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum MeasureUnit
    {
        [Description("Quantity")]
        Quantity = 1,
        [Description("Weight")]
        Weight = 2,
        [Description("Size")]
        Size = 3,
        [Description("Volume")]
        Volume = 4
    }
}
