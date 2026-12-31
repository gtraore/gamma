using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum CircleStatus
    {
        [Description("Requested")]
        Requested = 1,
        [Description("Active")]
        Active = 2,
        [Description("Inactive")]
        Inactive = 3
    }
}
