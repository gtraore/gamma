using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityPublicationStore : GenericStore<CommunityPublication>, ICommunityPublicationStore
    {
        public CommunityPublicationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
