using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DishCommentStore : GenericStore<DishComment>, IDishCommentStore
    {
        public DishCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
