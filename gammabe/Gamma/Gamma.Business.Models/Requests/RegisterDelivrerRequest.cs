using Gamma.Data.Entities;

namespace Gamma.Business.Models.Requests
{
    public class RegisterDelivrerRequest
    {
        public Delivrer Delivrer { get; set; }
        public string Password { get; set; }
    }
}
