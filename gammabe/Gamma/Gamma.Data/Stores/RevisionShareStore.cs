using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class RevisionShareStore : GenericStore<RevisionShare>, IRevisionShareStore
    {
        public RevisionShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
