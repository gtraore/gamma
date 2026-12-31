using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class ToolSelectionStore : GenericStore<ToolSelection>, IToolSelectionStore
    {
        public ToolSelectionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
