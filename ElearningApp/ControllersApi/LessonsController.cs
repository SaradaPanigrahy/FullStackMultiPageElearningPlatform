using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private readonly ILessonService _service;

    public LessonsController(ILessonService service)
    {
        _service = service;
    }

    [HttpGet("{courseId}")]
    public async Task<IActionResult> Get(int courseId)
    {
        return Ok(await _service.GetByCourse(courseId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(LessonCreateDto dto)
    {
        await _service.Add(dto);
        return StatusCode(201);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, LessonCreateDto dto)
    {
        await _service.Update(id, dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return Ok();
    }
}