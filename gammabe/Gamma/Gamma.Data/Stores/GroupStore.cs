using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class GroupStore : GenericStore<Group>, IGroupStore
    {
        public GroupStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
