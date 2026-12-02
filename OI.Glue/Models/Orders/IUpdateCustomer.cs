namespace OI.Glue.Models.Orders;

public interface IUpdateCustomer : ICreateCustomer
{
    public Guid Id { get; set; }
}