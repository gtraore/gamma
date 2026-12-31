using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Contracts
{
    public interface ITransactionStore : IGenericStore<Transaction>
    {
        IQueryable<Transaction> GetQueryWithCommand();
    }
}
