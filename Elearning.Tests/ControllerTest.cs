using Xunit;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

public class ControllerTests
{
    [Fact]
    public void SubmitQuiz_ShouldReturnJsonResult()
    {
        var context = TestDbContext.Create();

        context.Quizzes.Add(new Quiz
        {
            QuizId = 1,
            Questions = new List<Question>
            {
                new Question { CorrectAnswer = "A" }
            }
        });

        context.SaveChanges();

        var controller = new StudentController(context);

        var model = new QuizSubmission
        {
            QuizId = 1,
            Answers = new List<string> { "A" }
        };

        var result = controller.SubmitQuiz(model);

        Assert.IsType<JsonResult>(result);
    }
}