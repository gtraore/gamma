using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityVisibilityStore : GenericStore<CommunityVisibility>, ICommunityVisibilityStore
    {
        public CommunityVisibilityStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
