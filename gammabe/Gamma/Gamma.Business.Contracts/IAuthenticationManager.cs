using Gamma.Business.Models;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IAuthenticationManager.
    /// </summary>
    public interface IAuthenticationManager
    {
        Task<TokenInfo> GenerateToken(string userIdentifier);
        Task<Guid> GetReferenceId(User user);
        Task<User> ValidateLogin(Guid userId, string password, UserType? userType = null);
        Task<User> ValidateLogin(string identifier, string password, UserType? userType = null);
    }
}
