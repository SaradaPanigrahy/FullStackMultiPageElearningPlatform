public class LessonProgress
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public int LessonId { get; set; }

    public bool IsCompleted { get; set; }
}