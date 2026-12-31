using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CitizenshipStore : GenericStore<Citizenship>, ICitizenshipStore
    {
        public CitizenshipStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
