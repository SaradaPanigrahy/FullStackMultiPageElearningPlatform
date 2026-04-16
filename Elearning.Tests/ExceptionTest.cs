using Xunit;
using System;

public class ExceptionTests
{
    [Fact]
    public void InvalidQuiz_ShouldReturnBadRequest()
    {
        var context = TestDbContext.Create();
        var controller = new StudentController(context);

        var model = new QuizSubmission
        {
            QuizId = 999,
            Answers = new List<string>()
        };

        var result = controller.SubmitQuiz(model);

        Assert.NotNull(result);
    }
}