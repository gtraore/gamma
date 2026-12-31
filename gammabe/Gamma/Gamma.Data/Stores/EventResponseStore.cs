using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class EventResponseStore : GenericStore<EventResponse>, IEventResponseStore
    {
        public EventResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
