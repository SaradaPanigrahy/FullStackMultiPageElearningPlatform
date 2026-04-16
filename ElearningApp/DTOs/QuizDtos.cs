public class QuizCreateDto
{
    public int CourseId { get; set; }
    public int QuizId { get; set; }
    public string Title { get; set; } = "";
     public List<QuestionCreateDto> Questions { get; set; } = new();
}