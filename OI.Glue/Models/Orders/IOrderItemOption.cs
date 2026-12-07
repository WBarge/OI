namespace OI.Glue.Models.Orders;

public  interface IOrderItemOption
{
    Guid? Id { get; set; }
    Guid OrderItemId { get; set; }
    Guid ProductOptionId { get; set; }
    Guid OptionId { get; set; }
    Guid ProductId { get; set; }
    string Name { get; set; }
    decimal Price { get; set; }
}