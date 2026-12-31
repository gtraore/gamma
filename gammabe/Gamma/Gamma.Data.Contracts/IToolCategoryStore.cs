using System.Linq;
using Gamma.Data.Entities;

namespace Gamma.Data.Contracts
{
    public interface IToolCategoryStore : IGenericStore<ToolCategory>
    {
        IQueryable<ToolCategory> GetQueryWithCommand();
    }
}
