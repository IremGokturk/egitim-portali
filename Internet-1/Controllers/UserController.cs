using Internet_1.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Controllers
{
    public class UserController : Controller
    {
        private readonly CourseRepository _courses;
        private readonly AnnouncementRepository _news;

        public UserController(CourseRepository courses, AnnouncementRepository news)
        {
            _courses = courses;
            _news = news;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("role") == "admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            if (HttpContext.Session.GetString("role") != "user")
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.courseCount = _courses.Count();
            ViewBag.newsCount = _news.Count();
            return View();
        }
    }
}
