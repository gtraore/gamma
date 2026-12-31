using Microsoft.EntityFrameworkCore;
using Gamma.Data.Contexts;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Gamma.Data.Stores
{
    public class UserStore : GenericStore<User>, IUserStore
    {

        private static readonly string countryCodeExp = @"^(\+[0-9]+) (.*)";
        private static readonly string onlyNumbersExp = @"\D+";

        public UserStore(GammaContext gammaContext) : base(gammaContext)
        {

        }

        public async Task<User> FindAsync(string identifier, UserType? userType = null)
        {
            var sanitizedPhone = SanitizePhone(identifier);
            return await DbSet
                .Where(x => ((x.Email != null && x.Email == identifier) || (x.Phone != null && x.Phone == sanitizedPhone)) && x.Status == UserStatus.Active && (!userType.HasValue || x.Type == userType))
                .FirstAsync();
        }

        public string SanitizePhone(string phone)
        {
            var match = Regex.Match(phone, countryCodeExp);
            if (match.Groups.Count != 3) { return phone; }

            var numbersOnly = Regex.Replace(match.Groups[2].Value, onlyNumbersExp, "");
            var countryCode = match.Groups[1];
            string sanitizedPhone = $"{countryCode} {numbersOnly}";
            return sanitizedPhone;
        }
    }
}
