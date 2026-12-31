using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ToolCategoryStore : GenericStore<ToolCategory>, IToolCategoryStore
    {
        public ToolCategoryStore(GammaContext gammaContext) : base(gammaContext)
        {

        }

        public IQueryable<ToolCategory> GetQueryWithCommand()
        {
            return DbSet.AsQueryable();
        }
    }
}
