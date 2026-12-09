using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Internal_Models.Order;

public class OrderSearch :IOrderSearch
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal Total { get; set; }
    public bool IsPending { get; set; }
    public OrderStatus Status { get; internal set; }

    public string StatusAsString
    {
        get
        {
            return Enum.Parse<OrderStatus>(Status.ToString(),true).ToString();
        }
    }
}