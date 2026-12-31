using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityConversationStore : GenericStore<CommunityConversation>, ICommunityConversationStore
    {
        public CommunityConversationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
