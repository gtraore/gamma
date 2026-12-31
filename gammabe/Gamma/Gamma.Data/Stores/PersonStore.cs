using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PersonStore : GenericStore<Person>, IPersonStore
    {
        public PersonStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
