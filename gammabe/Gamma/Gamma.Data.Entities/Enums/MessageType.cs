using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum MessageType
    {
        [Description("Group")]
        Group = 1,
        [Description("Person")]
        Person = 2,
        [Description("Community")]
        Community = 3
    }
}