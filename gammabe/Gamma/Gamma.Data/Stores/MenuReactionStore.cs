using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class MenuReactionStore : GenericStore<MenuReaction>, IMenuReactionStore
    {
        public MenuReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
