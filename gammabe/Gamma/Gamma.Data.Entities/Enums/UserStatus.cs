using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum UserStatus
    {
        [Description("Active")]
        Active = 1,
        [Description("Inactive")]
        Inactive = 2,
        [Description("Unregistered")]
        Unregistered = 3,
        [Description("Deleted")]
        Deleted = 4
    }
}
