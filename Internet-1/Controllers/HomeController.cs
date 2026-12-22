using Internet_1.Mappings;
using Internet_1.Models;
using Internet_1.Repositories;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Internet_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CourseRepository _courses;
        private readonly AnnouncementRepository _news;
        private readonly UserRepository _users;
        private readonly EnrollmentRepository _enrollments;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(
            ILogger<HomeController> logger,
            CourseRepository courses,
            AnnouncementRepository news,
            UserRepository users,
            EnrollmentRepository enrollments,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _logger = logger;
            _courses = courses;
            _news = news;
            _users = users;
            _enrollments = enrollments;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Courses()
        {
            var email = HttpContext.Session.GetString("email");
            var currentUser = email == null ? null : _users.FindByEmail(email);
            var list = new List<CourseListViewModel>();

            foreach (var course in _courses.GetAll())
            {
                var enrolled = false;
                if (currentUser != null)
                {
                    enrolled = _enrollments.Find(currentUser.Id, course.Id) != null;
                }
                list.Add(CourseMapper.ToListItem(course, enrolled));
            }

            ViewBag.courseList = list;
            return View();
        }

        [HttpPost]
        public IActionResult Enroll(int courseId)
        {
            if (HttpContext.Session.GetString("role") != "user")
            {
                return RedirectToAction("Login");
            }

            var email = HttpContext.Session.GetString("email");
            var currentUser = email == null ? null : _users.FindByEmail(email);
            var course = _courses.GetById(courseId);
            if (currentUser == null || course == null)
            {
                return RedirectToAction("Courses");
            }

            if (_enrollments.Find(currentUser.Id, course.Id) == null)
            {
                var form = new EnrollmentFormViewModel();
                form.UserId = currentUser.Id;
                form.CourseId = course.Id;
                _enrollments.Add(EnrollmentMapper.ToEnrollment(form, DateTime.Now.ToString("dd.MM.yyyy")));
            }

            return RedirectToAction("MyCourses", "User");
        }

        public IActionResult Announcements()
        {
            ViewBag.newsList = _news.GetAll();
            return View();
        }

        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "User");
            }

            ViewBag.returnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel form, string? returnUrl)
        {
            ViewBag.returnUrl = returnUrl;
            if (form.Email == null || form.Password == null || form.Email == "" || form.Password == "")
            {
                ViewBag.error = "empty";
                return View();
            }

            var identityUser = await _userManager.FindByEmailAsync(form.Email);
            var portalUser = _users.FindByEmail(form.Email);
            if (identityUser == null && portalUser != null && portalUser.Password == form.Password)
            {
                identityUser = new ApplicationUser();
                identityUser.UserName = portalUser.Email;
                identityUser.Email = portalUser.Email;
                identityUser.FullName = portalUser.Name;
                identityUser.EmailConfirmed = true;
                var created = await _userManager.CreateAsync(identityUser, portalUser.Password);
                if (created.Succeeded)
                {
                    await _userManager.AddToRoleAsync(identityUser, portalUser.Role == "admin" ? "Admin" : "User");
                }
                else
                {
                    identityUser = await _userManager.FindByEmailAsync(form.Email);
                }
            }

            if (identityUser != null)
            {
                var result = await _signInManager.PasswordSignInAsync(identityUser, form.Password, false, false);
                if (result.Succeeded)
                {
                    HttpContext.Session.SetString("email", form.Email);
                    HttpContext.Session.SetString("name", identityUser.FullName);
                    HttpContext.Session.SetString("role", portalUser == null ? "user" : portalUser.Role);

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    if (portalUser != null && portalUser.Role == "admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }

                    return RedirectToAction("Index", "User");
                }
            }

            ViewBag.error = "wrong";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel form)
        {
            if (form.FirstName == null || form.LastName == null || form.Email == null || form.Password == null)
            {
                ViewBag.error = "empty";
                return View();
            }

            if (form.FirstName == "" || form.LastName == "" || form.Email == "" || form.Password == "")
            {
                ViewBag.error = "empty";
                return View();
            }

            if (form.Password != form.Password2)
            {
                ViewBag.error = "pass";
                return View();
            }

            var sameMail = _users.FindByEmail(form.Email);
            if (sameMail != null)
            {
                ViewBag.error = "mail";
                return View();
            }

            var newUser = UserMapper.ToUser(form);
            _users.Add(newUser);

            var identityUser = new ApplicationUser();
            identityUser.UserName = form.Email;
            identityUser.Email = form.Email;
            identityUser.FullName = newUser.Name;
            identityUser.EmailConfirmed = true;
            var created = await _userManager.CreateAsync(identityUser, form.Password);
            if (created.Succeeded)
            {
                await _userManager.AddToRoleAsync(identityUser, "User");
            }

            return RedirectToAction("Login", new { ok = 1 });
        }

        public IActionResult TestWithLayout()
        {
            return View();
        }

        public IActionResult TestWithOutLayout()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
