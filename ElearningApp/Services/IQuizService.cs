public interface IQuizService
{
    Task<List<QuizCreateDto>> GetByCourse(int courseId);
    Task Create(QuizCreateDto dto);
    Task Update(int id, QuizCreateDto dto);
    Task Delete(int id);
}