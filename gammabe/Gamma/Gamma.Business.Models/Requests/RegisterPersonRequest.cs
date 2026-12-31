using Gamma.Data.Entities;

namespace Gamma.Business.Models.Requests
{
    public class RegisterPersonRequest
    {
        public Person Person { get; set; }
        public string Password { get; set; }
    }
}
