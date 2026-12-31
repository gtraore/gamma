using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class MenuTypeStore : GenericStore<MenuType>, IMenuTypeStore
    {
        public MenuTypeStore(GammaContext gammaContext) : base(gammaContext)
        {

        }

        public IQueryable<MenuType> GetQueryWithCommand()
        {
            return DbSet.AsQueryable();
        }
    }
}
