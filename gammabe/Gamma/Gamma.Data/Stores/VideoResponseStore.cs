using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class VideoResponseStore : GenericStore<VideoResponse>, IVideoResponseStore
    {
        public VideoResponseStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
