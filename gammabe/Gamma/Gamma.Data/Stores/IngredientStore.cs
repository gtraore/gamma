using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class IngredientStore : GenericStore<Ingredient>, IIngredientStore
    {
        public IngredientStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
