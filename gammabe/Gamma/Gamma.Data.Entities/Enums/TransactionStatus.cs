using System.ComponentModel;

using System;
namespace Gamma.Data.Entities.Enums
{
    public enum TransactionStatus
    {
        [Description("InProcess")]
        InProcess = 1,
        [Description("Approved")]
        Approved = 2,
        [Description("Failed")]
        Failed = 3
    }
}
