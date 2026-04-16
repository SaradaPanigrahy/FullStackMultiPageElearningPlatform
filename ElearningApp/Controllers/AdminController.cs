using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // ================= COURSES =================

    public IActionResult Courses()
    {
        var courses = _context.Courses
            .Include(c => c.User)
            .Include(c => c.Lessons)
            .Include(c => c.Quizzes)
            .ToList();

        return View(courses);
    }

    public IActionResult AddCourse()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AddCourse(Course course)
    {
        var userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
            return RedirectToAction("Login", "Account");

        course.CreatedBy = userId.Value;
        course.CreatedAt = DateTime.Now;

        _context.Courses.Add(course);
        _context.SaveChanges();

        return RedirectToAction("Courses");
    }

    public IActionResult EditCourse(int id)
    {
        var course = _context.Courses.Find(id);
        return View(course);
    }

    [HttpPost]
    public IActionResult EditCourse(Course course)
    {
        var existing = _context.Courses.Find(course.CourseId);

        existing!.Title = course.Title;
        existing.Description = course.Description;
        existing.TutorName = course.TutorName;

        _context.SaveChanges();

        return RedirectToAction("Courses");
    }

    public IActionResult DeleteCourse(int id)
    {
        var course = _context.Courses.Find(id);

        _context.Courses.Remove(course!);
        _context.SaveChanges();

        return RedirectToAction("Courses");
    }

    // ================= COURSE DETAILS =================

    public IActionResult Details(int id)
    {
        var course = _context.Courses
            .Include(c => c.Lessons)
            .Include(c => c.Quizzes)
            .ThenInclude(q => q.Questions)
            .FirstOrDefault(c => c.CourseId == id);

        return View(course);
    }

    // ================= LESSON =================

    public IActionResult AddLesson(int courseId)
    {
        ViewBag.CourseId = courseId;
        return View();
    }

    [HttpPost]
    public IActionResult AddLesson(Lesson lesson)
    {
        _context.Lessons.Add(lesson);
        _context.SaveChanges();

        return RedirectToAction("Details", new { id = lesson.CourseId });
    }

    // ================= QUIZ =================

    public IActionResult AddQuiz(int courseId)
    {
        ViewBag.CourseId = courseId;
        return View();
    }

    [HttpPost]
    public IActionResult AddQuiz(Quiz quiz)
    {
        _context.Quizzes.Add(quiz);
        _context.SaveChanges();

        return RedirectToAction("Details", new { id = quiz.CourseId });
    }

    // ================= QUIZ DETAILS =================

    public IActionResult QuizDetails(int id)
    {
        var quiz = _context.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefault(q => q.QuizId == id);

        return View(quiz);
    }

    // ================= QUESTIONS =================

    public IActionResult AddQuestion(int quizId)
    {
        ViewBag.QuizId = quizId;
        return View();
    }

    [HttpPost]
    public IActionResult AddQuestion(Question q)
    {
        _context.Questions.Add(q);
        _context.SaveChanges();

        return RedirectToAction("QuizDetails", new { id = q.QuizId });
    }

     public IActionResult Students()
    {
        var enrollments = _context.Enrollments
            .Include(e => e.User)
            .Include(e => e.Course)
                .ThenInclude(c => c!.Lessons)
            .ToList();

        foreach (var e in enrollments)
        {
            int total = e.Course?.Lessons?.Count ?? 0;

            int completed = _context.LessonProgress
                .Count(lp =>
                    lp.UserId == e.UserId &&
                    lp.IsCompleted &&
                    _context.Lessons
                        .Any(l => l.LessonId == lp.LessonId && l.CourseId == e.CourseId)
                );

            e.Progress = total == 0 ? 0 : (completed * 100 / total);
        }

        _context.SaveChanges(); // optional but recommended

        return View(enrollments);
    }
}