using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class NeedProcessStore : GenericStore<NeedProcess>, INeedProcessStore
    {
        public NeedProcessStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
