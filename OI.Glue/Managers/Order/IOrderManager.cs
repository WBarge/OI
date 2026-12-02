using OI.Glue.Models.Common;
using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Order;

public interface IOrderManager
{
    Task<IOrder> CreateOrderAsync(ICreateOrder? request, CancellationToken cancellationToken = default);
    Task<PagedResult<IOrderSearch>> GetOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? requestPage,
        int? requestPageSize, CancellationToken cancellationToken = default);

    Task UpdateOrderAsync(IUpdateOrder request, CancellationToken cancellationToken= default);
    Task<IOrder?> GetOrderByIdAsync(Guid id, CancellationToken token = default);
    Task CancelOrderAsync(Guid id, CancellationToken token = default);

    Task<PagedResult<IOrderSearch>> GetCanceledOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? page, 
        int? pageSize, CancellationToken cancellationToken = default);

    Task CompleteOrderAsync(Guid id, CancellationToken token = default);
}
