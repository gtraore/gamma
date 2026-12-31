using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishSelectionStore : GenericStore<DishSelection>, IDishSelectionStore
    {
        public DishSelectionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
