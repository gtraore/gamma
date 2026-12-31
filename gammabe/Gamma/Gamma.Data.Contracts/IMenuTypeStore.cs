using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Contracts
{
    public interface IMenuTypeStore : IGenericStore<MenuType>
    {
        IQueryable<MenuType> GetQueryWithCommand();
    }
}
