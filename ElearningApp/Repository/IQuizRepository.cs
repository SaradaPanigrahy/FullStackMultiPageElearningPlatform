
public interface IQuizRepository
{
    Task<List<Quiz>> GetAllByCourse(int courseId);
    Task<Quiz?> GetById(int id);
    Task Add(Quiz quiz);
    Task Update(Quiz quiz);
    Task Delete(Quiz quiz);
}