using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PhotoReactionStore : GenericStore<PhotoReaction>, IPhotoReactionStore
    {
        public PhotoReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
