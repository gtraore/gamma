using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserPublicationResponseStore : GenericStore<UserPublicationResponse>, IUserPublicationResponseStore
    {
        public UserPublicationResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
