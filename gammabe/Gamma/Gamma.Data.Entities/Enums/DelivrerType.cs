using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum DelivrerType
    {
        [Description("Bike")]
        Bike = 1,
        [Description("Motorbike")]
        Motorbike = 2,
        [Description("TricycleCargo")]
        TricycleCargo = 3,
        [Description("Car")]
        Car = 4,
        [Description("Truck")]
        Truck = 5
    }
}
