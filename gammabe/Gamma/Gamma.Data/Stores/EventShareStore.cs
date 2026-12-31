using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class EventShareStore : GenericStore<EventShare>, IEventShareStore
    {
        public EventShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
