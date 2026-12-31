using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class BasketStore : GenericStore<Basket>, IBasketStore
    {
        public BasketStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
