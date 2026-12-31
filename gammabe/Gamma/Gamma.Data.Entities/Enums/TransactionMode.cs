using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum TransactionMode
    {
        [Description("OrangeMoney")]
        OrangeMoney = 1,
        [Description("BankingCard")]
        BankingCard = 2,
        [Description("Cashing")]
        Cashing = 3
    }
}
