using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ToolResponseStore : GenericStore<ToolResponse>, IToolResponseStore
    {
        public ToolResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
