using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PromotionReactionStore : GenericStore<PromotionReaction>, IPromotionReactionStore
    {
        public PromotionReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
