using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class MenuCommentStore : GenericStore<MenuComment>, IMenuCommentStore
    {
        public MenuCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
