using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum JonctionStatus
    {
        [Description("Invited")]
        Invited = 1,
        [Description("Active")]
        Active = 2,
        [Description("Inactive")]
        Inactive = 3
    }
}
