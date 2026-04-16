using Xunit;
using Microsoft.EntityFrameworkCore;
using System;

public class CourseTests
{
    // ---------------- CREATE ----------------
    [Fact]
    public void CreateCourse_ShouldSaveCourse()
    {
        var context = TestDbContext.Create();

        var course = new Course
        {
            Title = "C# Basics",
            Description = "Learn C# from scratch",
            TutorName = "John",
            CreatedBy = 1,
            CreatedAt = DateTime.Now
        };

        context.Courses.Add(course);
        context.SaveChanges();

        Assert.Equal(1, context.Courses.Count());
    }

    // ---------------- READ ----------------
    [Fact]
    public void ReadCourse_ShouldReturnCourse()
    {
        var context = TestDbContext.Create();

        var course = new Course
        {
            Title = "SQL",
            Description = "Database basics",
            TutorName = "Alice",
            CreatedBy = 1,
            CreatedAt = DateTime.Now
        };

        context.Courses.Add(course);
        context.SaveChanges();

        var result = context.Courses.FirstOrDefault();

        Assert.NotNull(result);
        Assert.Equal("SQL", result.Title);
        Assert.Equal("Alice", result.TutorName);
    }

    // ---------------- UPDATE ----------------
    [Fact]
    public void UpdateCourse_ShouldModifyCourse()
    {
        var context = TestDbContext.Create();

        var course = new Course
        {
            Title = "Old Title",
            Description = "Old Desc",
            TutorName = "John",
            CreatedBy = 1,
            CreatedAt = DateTime.Now
        };

        context.Courses.Add(course);
        context.SaveChanges();

        // update
        course.Title = "New Title";
        course.Description = "Updated Desc";

        context.SaveChanges();

        var updated = context.Courses.First();

        Assert.Equal("New Title", updated.Title);
        Assert.Equal("Updated Desc", updated.Description);
    }

    // ---------------- DELETE ----------------
    [Fact]
    public void DeleteCourse_ShouldRemoveCourse()
    {
        var context = TestDbContext.Create();

        var course = new Course
        {
            Title = "Delete Me",
            TutorName = "Test",
            CreatedBy = 1,
            CreatedAt = DateTime.Now
        };

        context.Courses.Add(course);
        context.SaveChanges();

        context.Courses.Remove(course);
        context.SaveChanges();

        Assert.Empty(context.Courses);
    }
}