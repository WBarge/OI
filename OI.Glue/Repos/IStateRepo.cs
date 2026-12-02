using OI.Glue.Models.Orders;

namespace OI.Glue.Repos;

public interface IStateRepo
{
    Task<IEnumerable<IState>> ListStatesAsync(CancellationToken cancellationToken = default);
}