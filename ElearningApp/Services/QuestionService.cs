using AutoMapper;
public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _repo;
    private readonly IMapper _mapper;

    public QuestionService(IQuestionRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<Question>> GetByQuiz(int quizId)
    {
        return await _repo.GetByQuiz(quizId);
    }

    public async Task Create(QuestionCreateDto dto)
    {
        var question = _mapper.Map<Question>(dto);
        await _repo.Add(question);
    }

    public async Task Update(int id, QuestionCreateDto dto)
    {
        var q = await _repo.GetById(id);
        if (q == null) return;

        q.QuestionText = dto.QuestionText;
        q.OptionA = dto.OptionA;
        q.OptionB = dto.OptionB;
        q.OptionC = dto.OptionC;
        q.OptionD = dto.OptionD;
        q.CorrectAnswer = dto.CorrectAnswer;

        await _repo.Update(q);
    }

    public async Task Delete(int id)
    {
        var q = await _repo.GetById(id);
        if (q != null)
            await _repo.Delete(q);
    }
}