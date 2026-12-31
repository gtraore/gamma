using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductCommentStore : GenericStore<ProductComment>, IProductCommentStore
    {
        public ProductCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
