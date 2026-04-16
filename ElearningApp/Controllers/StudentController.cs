using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class StudentController : Controller
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    // -----------------------------
    // COMMON PROGRESS METHOD
    // -----------------------------
    private int CalculateProgress(int userId, int courseId)
    {
        int totalLessons = _context.Lessons
            .Count(l => l.CourseId == courseId);

        int completedLessons = _context.LessonProgress
            .Where(lp => lp.UserId == userId && lp.IsCompleted)
            .Join(_context.Lessons,
                  lp => lp.LessonId,
                  l => l.LessonId,
                  (lp, l) => l)
            .Count(l => l.CourseId == courseId);

        int progress = totalLessons == 0
            ? 0
            : (completedLessons * 100) / totalLessons;

        return Math.Min(progress, 100); // prevent overflow
    }

    // -----------------------------
    // EXPLORE
    // -----------------------------
    public IActionResult Explore(string search)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var courses = _context.Courses
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
            .ToList();

        if (!string.IsNullOrEmpty(search))
        {
            courses = courses.Where(c =>
                c.Title.Contains(search) ||
                c.TutorName.Contains(search)
            ).ToList();
        }

        ViewBag.UserId = userId;
        return View(courses);
    }

    // -----------------------------
    // ENROLL
    // -----------------------------
    public IActionResult Enroll(int courseId)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var exists = _context.Enrollments
            .FirstOrDefault(e => e.CourseId == courseId && e.UserId == userId);

        if (exists == null)
        {
            _context.Enrollments.Add(new Enrollment
            {
                CourseId = courseId,
                UserId = userId,
                EnrolledAt = DateTime.Now,
                Progress = 0
            });

            _context.SaveChanges();
        }

        return RedirectToAction("Explore");
    }

    // -----------------------------
    // MY COURSES
    // -----------------------------
    public IActionResult MyCourses()
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var enrollments = _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .ToList();

        foreach (var e in enrollments)
        {
            e.Progress = CalculateProgress(userId, e.CourseId);
        }

        //  NO SaveChanges here (display only)

        return View(enrollments);
    }

    // -----------------------------
    // RESUME COURSE
    // -----------------------------
    public IActionResult Resume(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var course = _context.Courses
            .Include(c => c.Lessons)
            .FirstOrDefault(c => c.CourseId == id);

        var enrollment = _context.Enrollments
            .FirstOrDefault(e => e.UserId == userId && e.CourseId == id);

        ViewBag.Progress = enrollment?.Progress ?? 0;

        return View(course);
    }

    // -----------------------------
    // MARK LESSON
    // -----------------------------
    public IActionResult MarkLesson(int lessonId)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var exists = _context.LessonProgress
            .FirstOrDefault(x => x.UserId == userId && x.LessonId == lessonId);

        if (exists == null)
        {
            _context.LessonProgress.Add(new LessonProgress
            {
                UserId = userId,
                LessonId = lessonId,
                IsCompleted = true
            });

            _context.SaveChanges();
        }

        var lesson = _context.Lessons.FirstOrDefault(l => l.LessonId == lessonId);

        if (lesson != null)
        {
            int courseId = lesson.CourseId;

            int progress = CalculateProgress(userId, courseId);

            var enrollment = _context.Enrollments
                .FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment != null)
            {
                enrollment.Progress = progress;
                _context.SaveChanges(); //  only place where DB updates
            }
        }

        return Ok();
    }

    // -----------------------------
    // GET PROGRESS (JS)
    // -----------------------------
    public IActionResult GetProgress()
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var completed = _context.LessonProgress
            .Where(x => x.UserId == userId && x.IsCompleted)
            .Select(x => x.LessonId)
            .ToList();

        return Json(completed);
    }

    // -----------------------------
    // QUIZZES
    // -----------------------------
    public IActionResult Quizzes()
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var quizzes = _context.Quizzes
            .Include(q => q.Course)
            .Include(q => q.Questions)
            .Where(q => q.Course!.Enrollments.Any(e => e.UserId == userId))
            .ToList();

        var attempts = _context.QuizAttempts
            .Where(q => q.UserId == userId)
            .ToList();

        ViewBag.Attempts = attempts;

        return View(quizzes);
    }

    // -----------------------------
    // START QUIZ
    // -----------------------------
    public IActionResult StartQuiz(int id)
    {
        var quiz = _context.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefault(q => q.QuizId == id);

        return View(quiz);
    }

    // -----------------------------
    // SUBMIT QUIZ
    // -----------------------------
    [HttpPost]
    public IActionResult SubmitQuiz([FromBody] QuizSubmission model)
    {
       int userId = 1;

        if (HttpContext != null && HttpContext.Session != null)
        {
            userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        }

        var quiz = _context.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefault(q => q.QuizId == model.QuizId);
        if (quiz == null || quiz.Questions == null || quiz.Questions.Count == 0)
        {
            return BadRequest("Invalid Quiz");
        }

        int correct = 0;

        foreach (var q in quiz.Questions)
        {
            if (model.Answers.Count > 0 &&
                model.Answers.Contains(q.CorrectAnswer))
            {
                correct++;
            }
        }

        int score = (correct * 100) / quiz.Questions.Count;

        _context.QuizAttempts.Add(new QuizAttempt
        {
            UserId = userId,
            QuizId = model.QuizId,
            Score = score,
            AttemptDate = DateTime.Now
        });

        _context.SaveChanges();

        return Json(new
        {
            score,
            remark =
                score < 30 ? "Fail" :
                score < 60 ? "Try Again" :
                score < 80 ? "Good" :
                "Excellent"
        });
    }

    public IActionResult QuizResult(int id)
    {
        int userId = 1;

        if (HttpContext != null && HttpContext.Session != null)
        {
            userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        }

        var attempts = _context.QuizAttempts
            .Where(q => q.UserId == userId && q.QuizId == id)
            .OrderByDescending(q => q.AttemptDate)
            .ToList();

        return View(attempts);
    }

    private void TrackActivity(int userId)
    {
        var today = DateTime.Today;

        var alreadyLogged = _context.UserActivities
            .AsNoTracking()
            .Any(a => a.UserId == userId && a.ActivityDate == today);

        if (alreadyLogged) return;

        _context.UserActivities.Add(new UserActivity
        {
            UserId = userId,
            ActivityDate = today
        });

        _context.SaveChanges();
    }
    // -----------------------------
    // OVERVIEW (FIXED)
    // -----------------------------
    public IActionResult Overview()
    {
        int userId = 1;

        if (HttpContext != null && HttpContext.Session != null)
        {
            userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        }

        TrackActivity(userId);

    // -----------------------------
    // LAST 30 DAYS HEATMAP DATA
    // -----------------------------
        var last30Days = DateTime.Today.AddDays(-30);

        var activityData = _context.UserActivities
            .Where(a => a.UserId == userId && a.ActivityDate >= last30Days)
            .GroupBy(a => a.ActivityDate)
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .ToList();

        ViewBag.Activity = activityData;

        
        var enrollments = _context.Enrollments
            .Include(e => e.Course)
                .ThenInclude(c => c!.Lessons)
            .Include(e => e.Course)
                .ThenInclude(c => c!.Quizzes)
            .Where(e => e.UserId == userId)
            .ToList();

        int totalLessons = enrollments.Sum(e => e.Course!.Lessons.Count);
        int totalQuizzes = enrollments.Sum(e => e.Course!.Quizzes.Count);

        int completedLessons = _context.LessonProgress
            .Where(lp => lp.UserId == userId && lp.IsCompleted)
            .Select(lp => lp.LessonId)
            .Distinct()
            .Count();

        int completedQuizzes = _context.QuizAttempts
            .Where(q => q.UserId == userId)
            .Select(q => q.QuizId)
            .Distinct()
            .Count();

        int totalItems = totalLessons + totalQuizzes;
        int completedItems = completedLessons + completedQuizzes;

        double progress = totalItems == 0
            ? 0
            : (completedItems * 100.0 / totalItems);

        progress = Math.Min(progress, 100);

        var quizAttempts = _context.QuizAttempts
            .Where(q => q.UserId == userId)
            .Select(q => new { q.QuizId, q.Score })
            .ToList();

        double averageScore = 0;

        if (quizAttempts.Any())
        {
            averageScore = quizAttempts
                .GroupBy(q => q.QuizId)
                .Select(g => g.Max(x => x.Score))
                .Average();
        }

        var model = new OverviewViewModel
        {
            TotalCourses = enrollments.Count,
            TotalLessons = totalLessons,
            CompletedLessons = completedLessons,
            TotalQuizzes = totalQuizzes,
            QuizAttempts = completedQuizzes,
            ProgressPercent = progress,
            AverageScore = averageScore
        };

        return View(model);
    }

    // -----------------------------
    // PROFILE
    // -----------------------------
    public IActionResult Profile()
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var user = _context.Users
            .Include(u => u.Enrollments)
                .ThenInclude(e => e.Course)
            .FirstOrDefault(u => u.UserId == userId);

        if (user == null)
            return RedirectToAction("Login", "Account");

        //  REMOVE recalculation loop completely

        var completedCourses = user.Enrollments
            .Where(e => e.Progress == 100)
            .ToList();

        var model = new ProfileViewModel
        {
            User = user,
            CompletedCourses = completedCourses
        };

        return View(model);
    }


    // ================= UPDATE PROFILE =================
    [HttpPost]
    public IActionResult UpdateProfile(ProfileViewModel model, string NewPassword, string ConfirmPassword)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        var user = _context.Users.FirstOrDefault(u => u.UserId == userId);

        if (user != null)
        {
            //  Update basic info
            user.FullName = model.User.FullName;
            user.Email = model.User.Email;

            //  Update password ONLY if entered
            if (!string.IsNullOrEmpty(NewPassword))
            {
                if (NewPassword != ConfirmPassword)
                {
                    TempData["Error"] = "Passwords do not match";
                    return RedirectToAction("Profile");
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
            }

            _context.SaveChanges();

            TempData["Success"] = "Profile updated successfully";
        }

        return RedirectToAction("Profile");
    }
}