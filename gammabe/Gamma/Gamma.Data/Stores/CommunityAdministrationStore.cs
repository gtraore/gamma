using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityAdministrationStore : GenericStore<CommunityAdministration>, ICommunityAdministrationStore
    {
        public CommunityAdministrationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
