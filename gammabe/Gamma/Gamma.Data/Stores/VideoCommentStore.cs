using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class VideoCommentStore : GenericStore<VideoComment>, IVideoCommentStore
    {
        public VideoCommentStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
