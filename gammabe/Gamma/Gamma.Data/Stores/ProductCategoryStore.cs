using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ProductCategoryStore : GenericStore<ProductCategory>, IProductCategoryStore
    {
        public ProductCategoryStore(GammaContext gammaContext) : base(gammaContext)
        {

        }

        public IQueryable<ProductCategory> GetQueryWithCommand()
        {
            return DbSet.AsQueryable();
        }
    }
}
