using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
public class AccountController : Controller
{
    private readonly AuthService _service;
    private readonly AppDbContext _context;

    public AccountController(AuthService service, AppDbContext context)
    {
        _service = service;
        _context = context;

    }

    // ================= LOGIN GET =================
    public IActionResult Login()
    {
        return View();
    }

    // ================= LOGIN POST =================
    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _service.Login(dto);

        if (user == null)
        {
            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        //  STORE SESSION HERE 
        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("Role", user.Role);   //  THIS LINE

        _context.UserActivities.Add(new UserActivity
        {
            UserId = user.UserId,
            ActivityDate = DateTime.Today
        });

        _context.SaveChanges();
        // Redirect after login
        return RedirectToAction("Dashboard", "Home");
    }

    // ================= REGISTER GET =================
    public IActionResult Register()
    {
        return View();
    }

    // ================= REGISTER POST =================
    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        await _service.Register(dto);
        return RedirectToAction("Login");
    }

    // ================= LOGOUT =================
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}