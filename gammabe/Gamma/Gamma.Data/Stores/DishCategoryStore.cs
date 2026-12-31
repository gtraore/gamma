using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishCategoryStore : GenericStore<DishCategory>, IDishCategoryStore
    {
        public DishCategoryStore(GammaContext gammaContext) : base(gammaContext)
        {

        }

        public IQueryable<DishCategory> GetQueryWithCommand()
        {
            return DbSet.AsQueryable();
        }
    }
}
