using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishIngredientSelectionStore : GenericStore<DishIngredientSelection>, IDishIngredientSelectionStore
    {
        public DishIngredientSelectionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
