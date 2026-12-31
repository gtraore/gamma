using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CountryStore : GenericStore<Country>, ICountryStore
    {
        public CountryStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
