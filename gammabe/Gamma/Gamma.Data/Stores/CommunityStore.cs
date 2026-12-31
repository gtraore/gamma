using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityStore : GenericStore<Community>, ICommunityStore
    {
        public CommunityStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
