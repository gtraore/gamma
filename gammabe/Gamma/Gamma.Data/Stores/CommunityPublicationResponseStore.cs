using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityPublicationResponseStore : GenericStore<CommunityPublicationResponse>, ICommunityPublicationResponseStore
    {
        public CommunityPublicationResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
