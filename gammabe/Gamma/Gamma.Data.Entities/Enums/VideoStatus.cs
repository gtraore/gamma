using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum VideoStatus
    {
        [Description("Active")]
        Active = 1,
        [Description("Inactive")]
        Inactive = 2,
        [Description("Deleted")]
        Deleted = 3
    }
}
