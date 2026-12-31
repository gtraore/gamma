using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserPublicationVisibilityStore : GenericStore<UserPublicationVisibility>, IUserPublicationVisibilityStore
    {
        public UserPublicationVisibilityStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
