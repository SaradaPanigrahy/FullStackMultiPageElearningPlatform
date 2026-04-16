using AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Course, CourseReadDto>();
        CreateMap<CourseCreateDto, Course>();

        CreateMap<LessonCreateDto, Lesson>();

        CreateMap<RegisterDto, User>();

        CreateMap<QuestionCreateDto, Question>();
        CreateMap<QuizCreateDto, Quiz>();
    }
}