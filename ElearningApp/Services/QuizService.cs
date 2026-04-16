using AutoMapper;
public class QuizService : IQuizService
{
    private readonly IQuizRepository _repo;
    private readonly IMapper _mapper;

    public QuizService(IQuizRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<QuizCreateDto>> GetByCourse(int courseId)
    {
        var quizzes = await _repo.GetAllByCourse(courseId);

    return quizzes.Select(q => new QuizCreateDto
    {
        QuizId = q.QuizId,
        CourseId = q.CourseId,
        Title = q.Title,
        Questions = q.Questions.Select(x => new QuestionCreateDto
        {
            QuestionId = x.QuestionId,
            QuestionText = x.QuestionText,
            OptionA = x.OptionA,
            OptionB = x.OptionB,
            OptionC = x.OptionC,
            OptionD = x.OptionD
        }).ToList()
    }).ToList();
    }

    public async Task Create(QuizCreateDto dto)
    {
        var quiz = new Quiz
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            Questions = dto.Questions.Select(q => new Question
            {
                QuestionText = q.QuestionText,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer
            }).ToList()
        };

        await _repo.Add(quiz);
    }

    public async Task Update(int id, QuizCreateDto dto)
    {
        var quiz = await _repo.GetById(id);
        if (quiz == null) return;

        quiz.Title = dto.Title;
        await _repo.Update(quiz);
    }

    public async Task Delete(int id)
    {
        var quiz = await _repo.GetById(id);
        if (quiz != null)
            await _repo.Delete(quiz);
    }
}