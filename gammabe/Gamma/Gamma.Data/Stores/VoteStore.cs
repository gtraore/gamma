using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class VoteStore : GenericStore<Vote>, IVoteStore
    {
        public VoteStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
