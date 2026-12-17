using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Calendars
{
    [ApiController]
    [Route("api/calendar")]
    [Authorize]
    public class CalendarController : ControllerBase
    {
        private readonly CalendarService _service;

        public CalendarController(CalendarService service)
        {
            _service = service;
        }

        [HttpGet("{year:int}/{month:int}")]
        public async Task<ActionResult<CalendarDto>> GetCalendar([FromRoute] int year, [FromRoute] int month, [FromQuery] string timeZoneId = "Europe/Lisbon", CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();

            try
            {
                var calendar = await _service.GetCalendarDataAsync(userId, year, month, timeZoneId, ct);
                return Ok(calendar);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (TimeZoneNotFoundException)
            {
                return BadRequest($"The specified time zone '{timeZoneId}' was not found.");
            }
            catch (InvalidTimeZoneException)
            {
                return BadRequest($"The specified time zone '{timeZoneId}' is invalid.");
            }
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