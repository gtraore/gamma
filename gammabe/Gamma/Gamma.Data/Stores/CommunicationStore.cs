using Gamma.Data.Contexts;
using Gamma.Data.Contracts;

namespace Gamma.Data.Stores
{
    public class CommunicationStore : GenericStore<Entities.Communication>, ICommunicationStore
    {
        public CommunicationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
