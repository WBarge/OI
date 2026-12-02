using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Order;

public interface IStateManager
{
    /// <summary>
    /// Returns all states.
    /// </summary>
    Task<IEnumerable<IState>> ListStatesAsync(CancellationToken cancellationToken = default);
}
