using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ContractResponseStore : GenericStore<ContractResponse>, IContractResponseStore
    {
        public ContractResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
