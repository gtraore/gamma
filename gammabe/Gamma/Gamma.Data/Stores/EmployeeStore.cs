using Gamma.Data.Entities;
using Gamma.Data.Contexts;
using Gamma.Data.Contracts;

namespace Gamma.Data.Stores
{
    public class EmployeeStore : GenericStore<Employee>, IEmployeeStore
    {
        public EmployeeStore(GammaContext gammaContext) : base(gammaContext)
        {

        }
    }
}
