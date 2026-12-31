using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ContractShareStore : GenericStore<ContractShare>, IContractShareStore
    {
        public ContractShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
