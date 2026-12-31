using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Contracts
{
    public interface IDishCategoryStore : IGenericStore<DishCategory>
    {
        IQueryable<DishCategory> GetQueryWithCommand();
    }
}
