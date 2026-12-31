using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityPublicationCommentStore : GenericStore<CommunityPublicationComment>, ICommunityPublicationCommentStore
    {
        public CommunityPublicationCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
