public interface ILessonService
{
    Task<List<Lesson>> GetByCourse(int courseId);
    Task Add(LessonCreateDto dto);
    Task Update(int id, LessonCreateDto dto);
    Task Delete(int id);
}