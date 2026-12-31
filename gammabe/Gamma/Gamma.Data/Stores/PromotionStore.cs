using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PromotionStore : GenericStore<Promotion>, IPromotionStore
    {
        public PromotionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
