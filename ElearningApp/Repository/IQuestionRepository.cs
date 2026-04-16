public interface IQuestionRepository
{
    Task<List<Question>> GetByQuiz(int quizId);
    Task<Question?> GetById(int id);
    Task Add(Question question);
    Task Update(Question question);
    Task Delete(Question question);
}