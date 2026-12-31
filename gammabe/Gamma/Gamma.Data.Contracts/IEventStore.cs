using Gamma.Data.Entities;

namespace Gamma.Data.Contracts
{
    public interface IEventStore : IGenericStore<Event>
    {
    }
}
