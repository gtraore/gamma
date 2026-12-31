using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Contracts
{
    public interface IProductCategoryStore : IGenericStore<ProductCategory>
    {
        IQueryable<ProductCategory> GetQueryWithCommand();
    }
}
