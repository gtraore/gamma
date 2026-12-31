using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishIngredientStore : GenericStore<DishIngredient>, IDishIngredientStore
    {
        public DishIngredientStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
