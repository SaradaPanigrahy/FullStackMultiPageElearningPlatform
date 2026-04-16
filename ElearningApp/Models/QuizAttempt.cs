public class QuizAttempt
{
    public int QuizAttemptId { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public int Score { get; set; }
    public DateTime AttemptDate { get; set; }
}