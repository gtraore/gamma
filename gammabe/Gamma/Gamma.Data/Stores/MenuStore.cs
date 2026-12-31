using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class MenuStore : GenericStore<Menu>, IMenuStore
    {
        public MenuStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
