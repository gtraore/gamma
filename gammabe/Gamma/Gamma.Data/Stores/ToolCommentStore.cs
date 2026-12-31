using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ToolCommentStore : GenericStore<ToolComment>, IToolCommentStore
    {
        public ToolCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
