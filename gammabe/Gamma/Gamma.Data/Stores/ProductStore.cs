using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductStore : GenericStore<Product>, IProductStore
    {
        public ProductStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
