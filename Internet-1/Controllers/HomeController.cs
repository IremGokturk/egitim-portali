using Internet_1.Models;
using Internet_1.Repositories;
using Internet_1.ViewModels;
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

        public HomeController(ILogger<HomeController> logger, CourseRepository courses, AnnouncementRepository news, UserRepository users)
        {
            _logger = logger;
            _courses = courses;
            _news = news;
            _users = users;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Courses()
        {
            ViewBag.courseList = _courses.GetAll();
            return View();
        }

        public IActionResult Announcements()
        {
            ViewBag.newsList = _news.GetAll();
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel form)
        {
            if (form.Email == null || form.Password == null || form.Email == "" || form.Password == "")
            {
                ViewBag.error = "empty";
                return View();
            }

            var found = _users.FindByEmailAndPassword(form.Email, form.Password);
            if (found != null)
            {
                HttpContext.Session.SetString("email", found.Email);
                HttpContext.Session.SetString("name", found.Name);
                HttpContext.Session.SetString("role", found.Role);

                if (found.Role == "admin")
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "User");
            }

            ViewBag.error = "wrong";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        
       
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel form)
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

            var newUser = new AppUser();
            newUser.Name = form.FirstName + " " + form.LastName;
            newUser.Email = form.Email;
            newUser.Password = form.Password;
            newUser.Role = "user";
            _users.Add(newUser);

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