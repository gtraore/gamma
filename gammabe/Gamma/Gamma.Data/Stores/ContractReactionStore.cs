using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ContractReactionStore : GenericStore<ContractReaction>, IContractReactionStore
    {
        public ContractReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
