using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CircleStore : GenericStore<Circle>, ICircleStore
    {
        public CircleStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
