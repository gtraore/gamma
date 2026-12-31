using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum ShareType
    {
        [Description("Public")]
        Public = 1,
        [Description("Linked")]
        Linked = 2,
        [Description("Selected")]
        Selected = 3
    }
}
