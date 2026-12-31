using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductSelectionStore : GenericStore<ProductSelection>, IProductSelectionStore
    {
        public ProductSelectionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
