using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PromotionCommentStore : GenericStore<PromotionComment>, IPromotionCommentStore
    {
        public PromotionCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
