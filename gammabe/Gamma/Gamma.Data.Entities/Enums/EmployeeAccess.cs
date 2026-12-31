using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum EmployeeAccess
    {
        [Description("Administrator")]
        Administrator = 1,
        [Description("Agent")]
        Agent = 2
    }
}
