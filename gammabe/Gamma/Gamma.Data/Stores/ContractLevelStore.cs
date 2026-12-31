using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ContractLevelStore : GenericStore<ContractLevel>, IContractLevelStore
    {
        public ContractLevelStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
