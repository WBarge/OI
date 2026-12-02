using Hangfire;
using Microsoft.AspNetCore.Mvc;
using OI.Glue.Managers.Reporting;
using OI.Glue.Security;

namespace OI.Reporting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerListController(ILogger<CustomerListController> logger,IBackgroundJobClient backgroundJobClient,IClientContext clientContext) : ControllerBase
    {
        private readonly ILogger<CustomerListController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient ?? throw new ArgumentNullException(nameof(backgroundJobClient));

        private readonly IClientContext _clientContext = clientContext ?? throw new ArgumentNullException(nameof(clientContext));
        
        [HttpPost]
        public IActionResult CreateCustomerList([FromBody] Guid orderId, CancellationToken token)
        {
            _logger.LogInformation(" Queueing up the generating of an estimate ");
            string userName = _clientContext.DisplayName;
            string userId = _clientContext.UserId.ToString();
            Guid reportId = Guid.NewGuid();
            _backgroundJobClient.Enqueue<ICustomerReportManager>(rm => rm.CreateCustomerList(reportId, userName, userId, token));
            return Ok(reportId);
        }
    }
}
