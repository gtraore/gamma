using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class VideoShareStore : GenericStore<VideoShare>, IVideoShareStore
    {
        public VideoShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
