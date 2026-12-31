using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserPublicationShareStore : GenericStore<UserPublicationShare>, IUserPublicationShareStore
    {
        public UserPublicationShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
