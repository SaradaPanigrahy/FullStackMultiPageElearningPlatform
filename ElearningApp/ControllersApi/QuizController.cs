using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/quizzes")]
public class QuizController : ControllerBase
{
    private readonly IQuizService _service;

    public QuizController(IQuizService service)
    {
        _service = service;
    }

    [HttpGet("{courseId}")]
    public async Task<IActionResult> Get(int courseId)
    {
        return Ok(await _service.GetByCourse(courseId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(QuizCreateDto dto)
    {
        await _service.Create(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, QuizCreateDto dto)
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