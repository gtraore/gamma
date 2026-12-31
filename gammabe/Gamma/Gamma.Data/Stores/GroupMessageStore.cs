using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class GroupMessageStore : GenericStore<GroupMessage>, IGroupMessageStore
    {
        public GroupMessageStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
