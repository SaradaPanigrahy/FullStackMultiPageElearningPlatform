public class ProfileViewModel
{
    public User User { get; set; } = new();
    public List<Enrollment> CompletedCourses { get; set; } = new();
     public List<int> CompletedLessonIds { get; set; } = new();
}