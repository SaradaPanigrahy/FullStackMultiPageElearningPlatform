using Xunit;
using System.Linq;

public class LinqTests
{
    [Fact]
    public void ShouldReturnOnlyUserEnrollments()
    {
        var context = TestDbContext.Create();

        context.Enrollments.Add(new Enrollment { UserId = 1, CourseId = 1 });
        context.Enrollments.Add(new Enrollment { UserId = 2, CourseId = 2 });

        context.SaveChanges();

        var result = context.Enrollments
            .Where(e => e.UserId == 1)
            .ToList();

        Assert.Single(result);
    }
}