using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum BasketStatus
    {
        [Description("Empty")]
        Empty = 1,
        [Description("NotEmpty")]
        NotEmpty = 2,
        [Description("Deleted")]
        Deleted = 3
    }
}
