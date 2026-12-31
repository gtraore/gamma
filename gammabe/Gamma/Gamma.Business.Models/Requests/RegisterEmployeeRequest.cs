using Gamma.Data.Entities;

namespace Gamma.Business.Models.Requests
{
    public class RegisterEmployeeRequest
    {
        public Employee Employee { get; set; }
        public string Password { get; set; }
    }
}
