using OI.Data.Contexts;
using OI.Data.Model.Orders;
using OI.Data.Translators.Order;
using OI.Glue.Models.Orders;
using OI.Glue.Repos;

namespace OI.Data.Repos.Orders;

internal class StateRepo(OiServiceDbContext serviceDbContext) : BaseEfRepo<OiServiceDbContext,State>(serviceDbContext), IStateRepo
{
    public async Task<IEnumerable<IState>> ListStatesAsync(CancellationToken cancellationToken = default)
    {
        IEnumerable<IState> results = (await GetAllRecordsAsync(cancellationToken)).Select( s => s.Translate());
        return results;
    }
}