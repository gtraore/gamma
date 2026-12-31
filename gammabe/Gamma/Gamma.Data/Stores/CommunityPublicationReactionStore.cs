using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityPublicationReactionStore : GenericStore<CommunityPublicationReaction>, ICommunityPublicationReactionStore
    {
        public CommunityPublicationReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
