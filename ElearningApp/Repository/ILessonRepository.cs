public interface ILessonRepository
{
    Task<List<Lesson>> GetByCourseId(int courseId);
    Task<Lesson?> GetById(int id);
    Task Add(Lesson lesson);
    Task Update(Lesson lesson);
    Task Delete(Lesson lesson);
}