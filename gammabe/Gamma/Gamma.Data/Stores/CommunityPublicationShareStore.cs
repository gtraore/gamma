using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommunityPublicationShareStore : GenericStore<CommunityPublicationShare>, ICommunityPublicationShareStore
    {
        public CommunityPublicationShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
