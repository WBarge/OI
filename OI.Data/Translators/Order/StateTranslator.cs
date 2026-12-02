using OI.Data.Model.Orders;
using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Order;

internal static class StateTranslator
{
    public static IState Translate(this State state)
    {
        return new Internal_Models.Order.State
        {
            Name = state.Name,
            Code = state.Code
        };
    }
}