using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System.Threading.Tasks;

namespace Gamma.Data.Contracts
{
    public interface IUserStore : IGenericStore<User>
    {
        Task<User> FindAsync(string identifier, UserType? userType = null);
        string SanitizePhone(string phone);
    }
}
