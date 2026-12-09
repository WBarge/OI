using Hangfire;
using Microsoft.AspNetCore.Mvc;
using OI.Glue.Managers.Reporting;
using OI.Glue.Security;

namespace OI.Reporting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPriceInconsistencyController(ILogger<ProductPriceInconsistencyController> logger,IBackgroundJobClient backgroundJobClient,IClientContext clientContext) : ControllerBase
    {
        private readonly ILogger<ProductPriceInconsistencyController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient ?? throw new ArgumentNullException(nameof(backgroundJobClient));
        private readonly IClientContext _clientContext = clientContext ?? throw new ArgumentNullException(nameof(clientContext));

        [HttpPost]
        public IActionResult CreateProductList(CancellationToken token)
        {
            _logger.LogInformation(" Queueing up the generating of a product list report ");
            string userName = _clientContext.DisplayName;
            string userId = _clientContext.UserId.ToString();
            Guid reportId = Guid.NewGuid();
            _backgroundJobClient.Enqueue<IProductReportManager>(rm => rm.CreateProductPriceInconsistency(reportId, userName, userId, token));
            return Ok(reportId);
        }
    }
}
