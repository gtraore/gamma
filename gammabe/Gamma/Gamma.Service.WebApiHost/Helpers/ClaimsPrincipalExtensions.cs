using Gamma.Business.Extensions;
using Gamma.Data.Entities.Enums;
using System;
using System.Security.Claims;

namespace Gamma.Service.WebApiHost.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static bool ValidateIdentityAuthorisation(this ClaimsPrincipal principal, Guid userId)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            if (principal.IsInRole(UserType.Employee.ToDescriptionString()))
                return true;

            var nameIdentifier = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(nameIdentifier, out Guid tokenUserId))
            {
                return tokenUserId == userId;
            }
            else
            {
                throw new Exception("Invalid type provided");
            }
        }

        public static Guid GetIdentityUserId(this ClaimsPrincipal principal)
        {
            var nameIdentifier = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(nameIdentifier, out Guid tokenUserId))
            {
                return tokenUserId;
            }
            else
            {
                throw new Exception("Invalid type provided");
            }
        }
    }
}
