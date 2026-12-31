using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class GroupConversationStore : GenericStore<GroupConversation>, IGroupConversationStore
    {
        public GroupConversationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
