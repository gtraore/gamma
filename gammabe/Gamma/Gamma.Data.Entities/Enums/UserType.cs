using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum UserType
    {
        [Description("Employee")]
        Employee = 1,
        [Description("Delivrer")]
        Delivrer = 2,
        [Description("Provider")]
        Provider = 3,
        [Description("Person")]
        Person = 4
    }
}
