using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;

namespace Gamma.Data.Stores
{
    public class TemplateStore : GenericStore<Template>, ITemplateStore
    {
        public TemplateStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
