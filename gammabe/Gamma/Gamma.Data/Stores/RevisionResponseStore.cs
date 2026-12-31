using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class RevisionResponseStore : GenericStore<RevisionResponse>, IRevisionResponseStore
    {
        public RevisionResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
