using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class MenuShareStore : GenericStore<MenuShare>, IMenuShareStore
    {
        public MenuShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
