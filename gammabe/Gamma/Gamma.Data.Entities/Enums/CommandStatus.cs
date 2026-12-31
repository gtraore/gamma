using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum CommandStatus
    {
        [Description("Created")]
        Created = 1,
        [Description("ProviderNotified")]
        ProviderNotified = 2,
        [Description("Started")]
        Started = 3,
        [Description("Ready")]
        Ready = 4,
        [Description("OnTheWay")]
        OnTheWay = 5,
        [Description("Completed")]
        Completed = 6,
        [Description("Deleted")]
        Deleted = 7
    }
}
