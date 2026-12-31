using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ToolStore : GenericStore<Tool>, IToolStore
    {
        public ToolStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
