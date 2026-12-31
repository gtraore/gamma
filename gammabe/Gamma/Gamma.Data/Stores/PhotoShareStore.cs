using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class PhotoShareStore : GenericStore<PhotoShare>, IPhotoShareStore
    {
        public PhotoShareStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
