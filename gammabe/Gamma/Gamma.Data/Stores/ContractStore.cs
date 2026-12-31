using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ContractStore : GenericStore<Contract>, IContractStore
    {
        public ContractStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
