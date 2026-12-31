using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductShareStore : GenericStore<ProductShare>, IProductShareStore
    {
        public ProductShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
