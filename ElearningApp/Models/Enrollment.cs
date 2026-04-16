public class Enrollment
{
    public int EnrollmentId{get;set;}
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
    // Navigation
    public User? User { get; set; }
    public Course? Course { get; set; }
    public int Progress { get; set; } =0;

}