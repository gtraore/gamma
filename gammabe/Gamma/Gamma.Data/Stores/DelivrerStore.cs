using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class DelivrerStore : GenericStore<Delivrer>, IDelivrerStore
    {
        public DelivrerStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
