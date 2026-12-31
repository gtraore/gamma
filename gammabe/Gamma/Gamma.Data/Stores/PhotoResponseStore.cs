using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PhotoResponseStore : GenericStore<PhotoResponse>, IPhotoResponseStore
    {
        public PhotoResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
