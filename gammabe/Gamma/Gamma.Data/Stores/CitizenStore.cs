using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CitizenStore : GenericStore<Citizen>, ICitizenStore
    {
        public CitizenStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
