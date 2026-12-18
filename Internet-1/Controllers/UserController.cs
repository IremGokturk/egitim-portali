using Internet_1.Mappings;
using Internet_1.Repositories;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class UserController : Controller
    {
        private readonly CourseRepository _courses;
        private readonly AnnouncementRepository _news;
        private readonly UserRepository _users;
        private readonly EnrollmentRepository _enrollments;

        public UserController(CourseRepository courses, AnnouncementRepository news, UserRepository users, EnrollmentRepository enrollments)
        {
            _courses = courses;
            _news = news;
            _users = users;
            _enrollments = enrollments;
        }

        private IActionResult? Gate()
        {
            if (HttpContext.Session.GetString("role") == "admin" || User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            if (HttpContext.Session.GetString("role") != "user" && !User.IsInRole("User"))
            {
                return RedirectToAction("Login", "Home");
            }

            return null;
        }

        public IActionResult Index()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            var email = HttpContext.Session.GetString("email");
            var currentUser = email == null ? null : _users.FindByEmail(email);
            ViewBag.courseCount = _courses.Count();
            ViewBag.newsCount = _news.Count();
            ViewBag.myCourseCount = currentUser == null ? 0 : _enrollments.GetByUserId(currentUser.Id).Count;
            return View();
        }

        public IActionResult MyCourses()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            var email = HttpContext.Session.GetString("email");
            var currentUser = email == null ? null : _users.FindByEmail(email);
            var list = new List<EnrollmentViewModel>();
            if (currentUser != null)
            {
                foreach (var enrollment in _enrollments.GetByUserId(currentUser.Id))
                {
                    list.Add(EnrollmentMapper.ToViewModel(enrollment));
                }
            }

            ViewBag.enrollmentList = list;
            return View();
        }

        [HttpPost]
        public IActionResult LeaveCourse(int id)
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            var enrollment = _enrollments.GetById(id);
            var email = HttpContext.Session.GetString("email");
            var currentUser = email == null ? null : _users.FindByEmail(email);
            if (enrollment != null && currentUser != null && enrollment.UserId == currentUser.Id)
            {
                _enrollments.Delete(enrollment);
            }

            return RedirectToAction("MyCourses");
        }
    }
}
