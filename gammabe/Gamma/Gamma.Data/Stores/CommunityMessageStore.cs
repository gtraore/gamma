using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityMessageStore : GenericStore<CommunityMessage>, ICommunityMessageStore
    {
        public CommunityMessageStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
