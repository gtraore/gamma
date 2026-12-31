using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserPublicationReactionStore : GenericStore<UserPublicationReaction>, IUserPublicationReactionStore
    {
        public UserPublicationReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
