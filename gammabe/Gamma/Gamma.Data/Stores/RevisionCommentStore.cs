using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class RevisionCommentStore : GenericStore<RevisionComment>, IRevisionCommentStore
    {
        public RevisionCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
