using OI.Glue.Models.Common;
using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Order;

public interface IOrderManager
{
    /// <summary>
    /// Creates an order in the system
    /// </summary>
    /// <param name="request">The order to create.  IF this is null then an empty order will be created and returned. An unknown customerId will be cleared</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="OI.Common.Exceptions.RequestException"></exception>
    Task<IOrder> CreateOrderAsync(ICreateOrder? request, CancellationToken cancellationToken = default);

    /// <summary>
    /// get a limited view of orders in the system based on the criteria passed in
    /// </summary>
    /// <param name="filters"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<IOrderSearch>> GetOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? page, int? pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// get a limited view of orders in the system based on the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filters"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<IOrderSearch>> GetCanceledOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? page, int? pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// Completes the order identified by the specified ID.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <param name="token">A token that can cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="OI.Common.Exceptions.RequiredObjectException">Thrown when id is empty.</exception>
    Task CompleteOrderAsync(Guid id, CancellationToken token = default);

    /// <summary>
    /// Updates the order in the system
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="OI.Common.Exceptions.RequiredObjectException"></exception>
    Task UpdateOrderAsync(IUpdateOrder request, CancellationToken cancellationToken);

    /// <summary>
    /// get the order for the passed in id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="token"></param>
    /// <returns>
    ///     Will return null if the order is not found
    /// </returns>
    Task<IOrder?> GetOrderByIdAsync(Guid id, CancellationToken token = default);

    /// <summary>
    /// This will mark the order as canceled
    /// </summary>
    /// <param name="id"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task CancelOrderAsync(Guid id, CancellationToken token);

    /// <summary>
    /// Retrieves orders in a short representation.
    /// </summary>
    /// <param name="status">The order status to include.</param>
    /// <param name="customerId">The identifier of the customer whose orders to retrieve.</param>
    /// <param name="start">The start of the order date range.</param>
    /// <param name="end">The end of the order date range.</param>
    /// <param name="token">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching orders.</returns>
    Task<IEnumerable<IOrderSearch>> GetAllOrdersInShortVersion(OrderStatus status = OrderStatus.None, Guid? customerId = null, DateTime? start = null, DateTime? end = null, CancellationToken token = default);
}
