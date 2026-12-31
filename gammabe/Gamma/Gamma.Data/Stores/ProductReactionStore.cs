using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductReactionStore : GenericStore<ProductReaction>, IProductReactionStore
    {
        public ProductReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
