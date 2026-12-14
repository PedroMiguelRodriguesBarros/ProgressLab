using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Dashboards 
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> GetDashboard(CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var dashboard = await _service.GetDashboardDataAsync(userId, ct);
            if (dashboard == null)
            {
                return NotFound();
            }

            return Ok(dashboard);
        }
        
        private Guid GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out var parsedUserId))
            {
                throw new InvalidOperationException("The authenticated user does not have a valid ID.");
            }

            return parsedUserId;
        }  
    }
}