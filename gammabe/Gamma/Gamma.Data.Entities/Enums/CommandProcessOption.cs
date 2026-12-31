using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum CommandProcessOption
    {
        [Description("PickUp")]
        PickUp = 1,
        [Description("Delivery")]
        Delivery = 2,
        [Description("PickUpDelivery")]
        PickUpDelivery = 3
    }
}
