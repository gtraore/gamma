using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserPublicationStore : GenericStore<UserPublication>, IUserPublicationStore
    {
        public UserPublicationStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
