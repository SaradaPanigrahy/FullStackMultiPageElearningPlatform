using Xunit;
using System.Collections.Generic;

public class QuizTests
{
    [Fact]
    public void QuizScore_ShouldReturnCorrectValue()
    {
        var correctAnswers = new List<string> { "A", "B", "C" };
        var userAnswers = new List<string> { "A", "B", "C" };

        int correct = 0;

        for (int i = 0; i < correctAnswers.Count; i++)
        {
            if (correctAnswers[i] == userAnswers[i])
                correct++;
        }

        int score = (correct * 100) / correctAnswers.Count;

        Assert.Equal(100, score);
    }
}