using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class UserMessageStore : GenericStore<UserMessage>, IUserMessageStore
    {
        public UserMessageStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
