using Gamma.Data.Entities;

namespace Gamma.Business.Models.Requests
{
    public class RegisterProviderRequest
    {
        public Provider Provider { get; set; }
        public string Password { get; set; }
    }
}
