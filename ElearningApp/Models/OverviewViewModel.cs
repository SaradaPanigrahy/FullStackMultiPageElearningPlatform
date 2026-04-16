public class OverviewViewModel
{
    public int TotalCourses { get; set; }
    public int TotalLessons { get; set; }
    public int CompletedLessons { get; set; }

    public int TotalQuizzes { get; set; }
    public int QuizAttempts { get; set; }
    public double AverageScore { get; set; }

    public double ProgressPercent { get; set; }
}