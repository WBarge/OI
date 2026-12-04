using OI.Glue.Models.Common;
using OI.Glue.Models.Orders;

namespace OI.Glue.Repos;

public interface IOrderRepo
{
    /// <summary>
    /// gets an order from the persistence store
    /// </summary>
    /// <param name="orderId"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<IOrder?> GetOrderAsync(Guid orderId, CancellationToken token = default);

    /// <summary>
    /// gets the next available order number
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> GetNextOrderNumberAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order asynchronously.
    /// </summary>
    /// <param name="request">The information used to create the order.</param>
    /// <param name="orderNumber">The order number assigned to the order.</param>
    /// <param name="isPending">Whether the order is created with a pending status.</param>
    /// <param name="userCreating">The user creating the order.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the operation.</param>
    /// <returns>A task whose result contains the created order.</returns>
    Task<IOrder> CreateOrderAsync(ICreateOrder request, int orderNumber, bool isPending, string userCreating, CancellationToken cancellationToken = default);

    /// <summary>
    /// gets a limited order view based on the criteria passed in
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IEnumerable<IOrderSearch>> FindPagedOrderRecordsAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// gets the number of records in the system that meet the criteria passed in
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<long> GetOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// updates the order
    /// </summary>
    /// <param name="request"></param>
    /// <param name="userUpdating"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="OI.Common.Exceptions.RequiredObjectException"></exception>
    Task UpdateOrder(IUpdateOrder request, string userUpdating, CancellationToken cancellationToken = default);

    /// <summary>
    /// This sets the order into a canceled state.
    /// It is basically a soft delete
    /// </summary>
    /// <param name="id"></param>
    /// <param name="clientContextDisplayName"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    /// <exception cref="OI.Common.Exceptions.RequiredObjectException"></exception>
    Task SetCancelationDataForOrderAsync(Guid id, string clientContextDisplayName, CancellationToken token);

    /// <summary>
    /// gets a limited order view based on the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IEnumerable<IOrderSearch>> FindPagedCanceledOrderRecordsAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// gets the number of records in the system that meet the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<long> GetCanceledOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an order as completed.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <param name="completedDate">The date and time the order was completed.</param>
    /// <param name="completedByUserName">The name of the user who completed the order.</param>
    /// <param name="token">The token used to observe cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="OI.Common.Exceptions.RequiredObjectException">The order identified by <paramref name="id"/> does not exist.</exception>
    Task CompleteOrderAsync(Guid id, DateTime completedDate, string completedByUserName, CancellationToken token = default);

    /// <summary>
    /// Retrieves orders in a compact search representation, optionally filtered by status, customer, and date range.
    /// </summary>
    /// <remarks>The date range includes the entire days represented by start and end.</remarks>
    /// <param name="status">The order status to include.</param>
    /// <param name="customerId">The identifier of the customer whose orders to retrieve.</param>
    /// <param name="start">The earliest date, inclusive, for orders to include.</param>
    /// <param name="end">The latest date, inclusive, for orders to include.</param>
    /// <param name="token">A cancellation token to observe while retrieving the orders.</param>
    /// <returns>The matching orders in their compact search representation.</returns>
    Task<IEnumerable<IOrderSearch>> GetAllOrdersInShortVersion(OrderStatus status = OrderStatus.None, Guid? customerId = null, DateTime? start = null, DateTime? end = null, CancellationToken token = default);
}
