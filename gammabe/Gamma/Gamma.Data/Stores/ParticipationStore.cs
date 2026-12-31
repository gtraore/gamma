using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ParticipationStore : GenericStore<Participation>, IParticipationStore
    {
        public ParticipationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
