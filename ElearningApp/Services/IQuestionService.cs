public interface IQuestionService
{
    Task<List<Question>> GetByQuiz(int quizId);
    Task Create(QuestionCreateDto dto);
    Task Update(int id, QuestionCreateDto dto);
    Task Delete(int id);
}