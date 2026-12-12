using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Exercises
{
    [ApiController]
    [Route("api/exercises")]
    public class ExerciseController : ControllerBase
    {
        private readonly ExerciseService _service;


        public ExerciseController(ExerciseService exerciseService)
        {
            _service = exerciseService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ExerciseDetailedDto>> Create([FromBody] CreateExerciseDto dto, CancellationToken ct)
        {
            var exercise = await _service.CreateAsync(dto, ct);
            if (exercise == null)
                return BadRequest("Failed to create exercise.");

            return CreatedAtAction(nameof(GetById), new { id = exercise.ExerciseId }, exercise);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ExerciseDetailedDto>> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var exercise = await _service.GetByIdAsync(id, ct);
            if (exercise == null)
                return NotFound();

            return Ok(exercise);
        }

        [HttpGet]
        public async Task<ActionResult<List<ExerciseSummaryDto>>> GetAll(int page = 1, int pageSize = 100, CancellationToken ct = default)
        {
            var exercises = await _service.GetAllAsync(page, pageSize, ct);
            return Ok(exercises);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            var deleted = await _service.DeleteAsync(id, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ExerciseDetailedDto>> Update([FromRoute] Guid id, [FromBody] UpdateExerciseDto dto, CancellationToken ct)
        {
            var updatedExercise = await _service.UpdateAsync(id, dto, ct);
            if (updatedExercise == null)
                return NotFound();

            return Ok(updatedExercise);
        }


        [HttpGet("{id:guid}/history")]
        [Authorize]
        public async Task<ActionResult<ExerciseHistoryDto>> GetHistory([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var exerciseInfo = await _service.GetByIdWithHistoryAsync(id, userId, ct);
            if (exerciseInfo == null)
                return NotFound();

            return Ok(exerciseInfo);
        }

        [HttpGet("{id:guid}/personal-records")]
        [Authorize]
        public async Task<ActionResult<ExercisePersonalRecordsDto>> GetPersonalRecords([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            var personalRecords = await _service.GetPersonalRecordsAsync(id, userId, ct);
            if (personalRecords == null)
                return NotFound();

            return Ok(personalRecords);
        }

        [HttpGet("{id:guid}/progress")]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<ExerciseProgressDto>>> GetProgress([FromRoute] Guid id, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            if (from.HasValue && to.HasValue && from.Value > to.Value)
            {
                return BadRequest("'from' cannot be later than 'to'.");
            }

            var exerciseProgress = await _service.GetExerciseProgressAsync(id, userId, from, to,ct);
            if (exerciseProgress == null)
                return NotFound();

            return Ok(exerciseProgress);    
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