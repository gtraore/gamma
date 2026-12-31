using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class TransactionStore : GenericStore<Transaction>, ITransactionStore
    {
        public TransactionStore(GammaContext context) : base(context)
        {

        }
        
        public IQueryable<Transaction> GetQueryWithCommand()
        {
            return DbSet.AsQueryable();
            //return DbSet.Include(x => x.Command).AsQueryable();
        }
    }
}
