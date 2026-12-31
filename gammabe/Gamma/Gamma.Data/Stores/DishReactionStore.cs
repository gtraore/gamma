using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishReactionStore : GenericStore<DishReaction>, IDishReactionStore
    {
        public DishReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
