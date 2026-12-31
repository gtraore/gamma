using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class NeedLevelStore : GenericStore<NeedLevel>, INeedLevelStore
    {
        public NeedLevelStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
