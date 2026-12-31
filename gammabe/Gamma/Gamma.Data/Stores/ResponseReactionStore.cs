using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ResponseReactionStore : GenericStore<ResponseReaction>, IResponseReactionStore
    {
        public ResponseReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
