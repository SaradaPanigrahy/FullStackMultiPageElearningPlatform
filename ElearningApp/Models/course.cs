public class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    public string TutorName { get; set; } = "";


    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } 

    // Navigation
    public User? User { get; set; }

    public List<Lesson> Lessons { get; set; } = new();
    public List<Quiz> Quizzes { get; set; } = new();

    public List<Enrollment> Enrollments { get; set; } = new();
}