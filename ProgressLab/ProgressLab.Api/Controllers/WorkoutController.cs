using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Workouts
{
    [Authorize]
    [ApiController]
    [Route("api/workouts")]
    public class WorkoutController : ControllerBase
    {
        private readonly WorkoutService _service;


        public WorkoutController(WorkoutService workoutService)
        {
            _service = workoutService;
        }

        [HttpPost]
        public async Task<ActionResult<WorkoutDetailedDto>> Create([FromBody] CreateWorkoutDto dto, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var workout = await _service.CreateAsync(dto, userId, ct);
            if (workout == null)
                return BadRequest();

            return CreatedAtAction(nameof(GetById), new { id = workout.WorkoutId }, workout);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<WorkoutDetailedDto>> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var workout = await _service.GetByIdAsync(id, userId, ct);
            if (workout == null)
                return NotFound();

            return Ok(workout);
        }

        [HttpGet]
        public async Task<ActionResult<List<WorkoutSummaryDto>>> GetAll(int page = 1, int pageSize = 100, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();

            var workouts = await _service.GetAllAsync(page, pageSize, userId, ct);
            return Ok(workouts);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<WorkoutDetailedDto>> Update([FromRoute] Guid id, [FromBody] UpdateWorkoutDto dto, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var workout = await _service.UpdateAsync(id, userId, dto, ct);
            if (workout == null)
                return NotFound();

            return Ok(workout);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var deleted = await _service.DeleteAsync(id, userId, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{workoutId:guid}/exercises/{exerciseId:guid}")]
        public async Task<IActionResult> AddExercise([FromRoute] Guid workoutId, [FromRoute] Guid exerciseId, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            try
                {
                    await _service.AddExerciseAsync(workoutId, exerciseId, userId, ct);
                    return NoContent();
                }
                catch (ArgumentException)
                {
                    return NotFound();
                }
                catch (InvalidOperationException)
                {
                    return Conflict();
                }
        }

        [HttpPut("{workoutId:guid}/exercises/{exerciseId:guid}/order")]
        public async Task<IActionResult> UpdateExerciseOrder([FromRoute] Guid workoutId, [FromRoute] Guid exerciseId, [FromBody] UpdateWorkoutExerciseOrderDto dto, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _service.UpdateExerciseOrderAsync(workoutId, exerciseId, userId, dto.NewOrder, ct);
                return NoContent();
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{workoutId:guid}/exercises/{exerciseId:guid}")] 
        public async Task<IActionResult> RemoveExercise([FromRoute] Guid workoutId, [FromRoute] Guid exerciseId, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _service.RemoveExerciseAsync(workoutId, exerciseId, userId, ct);
                return NoContent();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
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


