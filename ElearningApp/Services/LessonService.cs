using Microsoft.EntityFrameworkCore;
using AutoMapper;
public class LessonService : ILessonService
{
    private readonly ILessonRepository _repo;
    private readonly IMapper _mapper;

    public LessonService(ILessonRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<Lesson>> GetByCourse(int courseId)
    {
        return await _repo.GetByCourseId(courseId);
    }

    public async Task Add(LessonCreateDto dto)
    {
        var lesson = _mapper.Map<Lesson>(dto);
        await _repo.Add(lesson);
    }

    public async Task Update(int id, LessonCreateDto dto)
    {
        var lesson = await _repo.GetById(id);
        if (lesson == null) return;

        lesson.Title = dto.Title;
        lesson.Content = dto.Content;
        lesson.OrderIndex = dto.OrderIndex;

        await _repo.Update(lesson);
    }

    public async Task Delete(int id)
    {
        var lesson = await _repo.GetById(id);
        if (lesson != null)
            await _repo.Delete(lesson);
    }
}