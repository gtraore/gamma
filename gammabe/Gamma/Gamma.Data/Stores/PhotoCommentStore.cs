using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PhotoCommentStore : GenericStore<PhotoComment>, IPhotoCommentStore
    {
        public PhotoCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
