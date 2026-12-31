using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PromotionShareStore : GenericStore<PromotionShare>, IPromotionShareStore
    {
        public PromotionShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
