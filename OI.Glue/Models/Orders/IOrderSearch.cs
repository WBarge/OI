using System.Text.Json.Serialization;

namespace OI.Glue.Models.Orders;

public interface IOrderSearch
{
    Guid Id { get; set; }

    Guid CustomerId { get; set; }
    string CustomerName { get; set; }
    int OrderNumber { get; set; }
    string PhoneNumber { get; set; }
    DateTime OrderDate { get; set; }
    DateTime? CompletedDate { get; set; }
    decimal Total { get; set; }
    bool IsPending { get; set; }
    OrderStatus Status { get; }

    [JsonIgnore]
    string StatusAsString { get;}
}