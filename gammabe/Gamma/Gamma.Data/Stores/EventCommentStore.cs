using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class EventCommentStore : GenericStore<EventComment>, IEventCommentStore
    {
        public EventCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
