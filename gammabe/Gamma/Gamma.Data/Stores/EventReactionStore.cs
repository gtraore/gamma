using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class EventReactionStore : GenericStore<EventReaction>, IEventReactionStore
    {
        public EventReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
