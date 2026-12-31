using log4net;
using Microsoft.IdentityModel.Tokens;
using Gamma.Business.Contracts;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'authentification dans l'espace de travail.
    /// </summary>
    public class AuthenticationManager : IAuthenticationManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(AuthenticationManager));
        private readonly IApplicationUnitOfWork _uow;
        private NumberFormatInfo _numberFormatInfo;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="AuthenticationManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public AuthenticationManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
            _numberFormatInfo = new CultureInfo("en-US").NumberFormat;
            _numberFormatInfo.NumberDecimalDigits = 7;
        }

        /// <inheritdoc/>
        public async Task<Guid> GetReferenceId(User user)
        {
            if (user.Type == UserType.Employee)
            {
                var employe = await _uow.EmployeeStore.FindAsync(x => x.UserId == user.Id);
                if (employe != null)
                {
                    return employe.Id;
                }
            }
            else if (user.Type == UserType.Delivrer)
            {
                var delivrer = await _uow.DelivrerStore.FindAsync(x => x.UserId == user.Id);
                if (delivrer != null)
                {
                    return delivrer.Id;
                }
            }
            else if (user.Type == UserType.Provider)
            {
                var provider = await _uow.ProviderStore.FindAsync(x => x.UserId == user.Id);
                if (provider != null)
                {
                    return provider.Id;
                }
            }
            else if (user.Type == UserType.Person)
            {
                var person = await _uow.PersonStore.FindAsync(x => x.UserId == user.Id);
                if (person != null)
                {
                    return person.Id;
                }
            }
            return new Guid();
        }

        /// <inheritdoc/>
        public async Task<User> ValidateLogin(string identifier, string password, UserType? userType = null)
        {
            User userToValidate = await _uow.UserStore.FindAsync(identifier, userType);
            return ValidateLogin(userToValidate, password);
        }

        public async Task<User> ValidateLogin(Guid userId, string password, UserType? userType = null)
        {
            User userToValidate = await _uow.UserStore.FindAsync(x => x.Id == userId && (userType == null || x.Type == userType));
            return ValidateLogin(userToValidate, password);
        }

        /// <inheritdoc/>
        public User ValidateLogin(User userToValidate, string password)
        {
            if (userToValidate != null)
            {
                PasswordHashSalt passwordHashSalt = new PasswordHashSalt
                {
                    Hash = userToValidate.PasswordHash,
                    Salt = userToValidate.PasswordSalt
                };

                if (PasswordUtils.ValidatePassword(password, passwordHashSalt))
                {
                    return userToValidate;
                }
            }

            return null;
        }

        /// <inheritdoc/>W
        public async Task<TokenInfo> GenerateToken(string userIdentifier)
        {
            var user = await _uow.UserStore.FindAsync(userIdentifier);
            if (user != null)
            {
                var role = user.Type.ToDescriptionString();
                var nameIdentifier = user.Id.ToString();
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(SecurityUtils.Secret);
                DateTime expirationTime = DateTime.UtcNow.AddDays(30);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, userIdentifier), new Claim(ClaimTypes.Role, role), new Claim(ClaimTypes.NameIdentifier, nameIdentifier) }),
                    Expires = expirationTime,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);

                TimeSpan span = expirationTime.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));

                return new TokenInfo
                {
                    Token = tokenHandler.WriteToken(token),
                    ExpirationTime = span.TotalSeconds.ToString("0.0", _numberFormatInfo)
                };
            }
            else
            {
                return null;
            }
        }
    }
}
