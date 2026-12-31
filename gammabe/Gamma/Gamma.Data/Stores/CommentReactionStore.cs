using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System.Linq;

namespace Gamma.Data.Stores
{
    public class CommentReactionStore : GenericStore<CommentReaction>, ICommentReactionStore
    {
        public CommentReactionStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
