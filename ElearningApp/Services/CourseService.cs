using AutoMapper;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;
    private readonly IMapper _mapper;

    public CourseService(ICourseRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<CourseReadDto>> GetAll()
    {
        var courses = await _repo.GetAllAsync();
        return _mapper.Map<List<CourseReadDto>>(courses);
    }

    public async Task<CourseReadDto?> GetById(int id)
    {
        var course = await _repo.GetByIdAsync(id);

        if (course == null)
            return null;

        return _mapper.Map<CourseReadDto>(course);
    }

    public async Task<int> Create(CourseCreateDto dto)
    {
        var course = _mapper.Map<Course>(dto);
        course.CreatedAt = DateTime.UtcNow;

        await _repo.AddAsync(course);
        return course.CourseId;
    }

    public async Task<bool> Update(int id, CourseCreateDto dto)
    {
        var course = await _repo.GetByIdAsync(id);
        if (course == null) return false;

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.TutorName = dto.TutorName;

        await _repo.UpdateAsync(course);
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var course = await _repo.GetByIdAsync(id);
        if (course == null) return false;

        await _repo.DeleteAsync(id);
        return true;
    }
}