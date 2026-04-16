public interface ICourseService
{
    Task<List<CourseReadDto>> GetAll();
    Task<CourseReadDto?> GetById(int id);
    Task<int> Create(CourseCreateDto dto);
    Task<bool> Update(int id, CourseCreateDto dto);
    Task<bool> Delete(int id);
}