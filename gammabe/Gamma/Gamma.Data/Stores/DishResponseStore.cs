using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishResponseStore : GenericStore<DishResponse>, IDishResponseStore
    {
        public DishResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
