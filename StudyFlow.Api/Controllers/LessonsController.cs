using Microsoft.AspNetCore.Mvc;
using StudyFlow.Api.Dtos;
using StudyFlow.Api.Services;

namespace StudyFlow.Api.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/lessons")]
[Produces("application/json")]
public class LessonsController : ControllerBase
{
    private readonly ILessonService _lessonService;

    public LessonsController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LessonResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<LessonResponse>>> GetByCourse(Guid courseId)
    {
        var lessons = await _lessonService.GetByCourseIdAsync(courseId);

        if (lessons is null)
        {
            return NotFound(new { message = "Curso não encontrado." });
        }

        return Ok(lessons);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LessonResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonResponse>> Create(Guid courseId, [FromBody] CreateLessonRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var lesson = await _lessonService.CreateAsync(courseId, request);

        if (lesson is null)
        {
            return NotFound(new { message = "Curso não encontrado." });
        }

        return CreatedAtAction(nameof(GetByCourse), new { courseId }, lesson);
    }

    [HttpPut("{lessonId:guid}/complete")]
    [ProducesResponseType(typeof(LessonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonResponse>> Complete(Guid courseId, Guid lessonId)
    {
        var lesson = await _lessonService.CompleteAsync(courseId, lessonId);

        if (lesson is null)
        {
            return NotFound(new { message = "Aula não encontrada para este curso." });
        }

        return Ok(lesson);
    }
}
