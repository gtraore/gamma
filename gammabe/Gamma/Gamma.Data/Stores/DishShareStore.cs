using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishShareStore : GenericStore<DishShare>, IDishShareStore
    {
        public DishShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
