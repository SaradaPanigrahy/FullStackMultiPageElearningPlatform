using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/questions")]
public class QuestionController : ControllerBase
{
    private readonly IQuestionService _service;

    public QuestionController(IQuestionService service)
    {
        _service = service;
    }

    [HttpGet("{quizId}")]
    public async Task<IActionResult> Get(int quizId)
    {
        return Ok(await _service.GetByQuiz(quizId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(QuestionCreateDto dto)
    {
        await _service.Create(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, QuestionCreateDto dto)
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