using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OI.Glue.Managers.Reporting;
using OI.Glue.Security;
using OI.Reporting.Models.Requests;

namespace OI.Reporting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserOrderBreakDownController(ILogger<UserOrderBreakDownController> logger, IBackgroundJobClient backgroundJobClient, IClientContext clientContext) : ControllerBase
    {
        private readonly ILogger<UserOrderBreakDownController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient ?? throw new ArgumentNullException(nameof(backgroundJobClient));
        private readonly IClientContext _clientContext = clientContext ?? throw new ArgumentNullException(nameof(clientContext));

        [HttpPost]
        public IActionResult CreateOrderListReport([FromBody] CreateOnOrderStatusParametersRequest request,
            CancellationToken token)
        {
            _logger.LogInformation(" Queueing up the generating of a User Order Break Down report ");
            string userName = _clientContext.DisplayName;
            string userId = _clientContext.UserId;
            Guid reportId = Guid.NewGuid();
            _backgroundJobClient.Enqueue<IUserReportManager>(rm => rm.CreateUserOrderBreakDown(reportId, userName, userId,
                request.StartDate, request.EndDate, request.OrderStatus, token));
            return Ok(reportId);
        }
    }
}
