using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class RevisionStore : GenericStore<Revision>, IRevisionStore
    {
        public RevisionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
