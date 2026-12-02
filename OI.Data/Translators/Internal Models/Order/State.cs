using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Internal_Models.Order;

internal class State:IState
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}