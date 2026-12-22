using Internet_1.Mappings;
using Internet_1.Models;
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

        private AppUser? CurrentUser()
        {
            var email = HttpContext.Session.GetString("email");
            return email == null ? null : _users.FindByEmail(email);
        }

        private List<EnrollmentViewModel> MyEnrollmentList(AppUser currentUser)
        {
            var list = new List<EnrollmentViewModel>();
            foreach (var enrollment in _enrollments.GetByUserId(currentUser.Id))
            {
                list.Add(EnrollmentMapper.ToViewModel(enrollment));
            }

            return list;
        }

        public IActionResult Index()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "dashboard";
            var currentUser = CurrentUser();
            var myList = currentUser == null ? new List<EnrollmentViewModel>() : MyEnrollmentList(currentUser);
            ViewBag.courseCount = _courses.Count();
            ViewBag.newsCount = _news.Count();
            ViewBag.myCourseCount = myList.Count;
            ViewBag.completedCount = myList.Count(x => x.Progress >= 100);
            ViewBag.enrollmentList = myList;
            ViewBag.newsList = _news.GetAll().Take(3).ToList();
            return View();
        }

        public IActionResult MyCourses()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "learning";
            var currentUser = CurrentUser();
            ViewBag.enrollmentList = currentUser == null ? new List<EnrollmentViewModel>() : MyEnrollmentList(currentUser);
            return View();
        }

        public IActionResult Catalog()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "catalog";
            var currentUser = CurrentUser();
            var list = new List<CourseListViewModel>();
            foreach (var course in _courses.GetAll())
            {
                var enrolled = currentUser != null && _enrollments.Find(currentUser.Id, course.Id) != null;
                list.Add(CourseMapper.ToListItem(course, enrolled));
            }

            ViewBag.courseList = list;
            return View();
        }

        public IActionResult SearchCatalog(string? text)
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return Unauthorized();
            }

            var currentUser = CurrentUser();
            var list = new List<CourseListViewModel>();
            foreach (var course in _courses.Search(text))
            {
                var enrolled = currentUser != null && _enrollments.Find(currentUser.Id, course.Id) != null;
                list.Add(CourseMapper.ToListItem(course, enrolled));
            }

            return Json(list);
        }

        public IActionResult CourseDetail(int id)
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            var course = _courses.GetById(id);
            if (course == null)
            {
                return RedirectToAction("Catalog");
            }

            ViewBag.menu = "catalog";
            var currentUser = CurrentUser();
            var enrolled = currentUser == null ? null : _enrollments.Find(currentUser.Id, course.Id);
            ViewBag.course = CourseMapper.ToListItem(course, enrolled != null);
            ViewBag.progress = enrolled == null ? 0 : enrolled.Progress;
            return View();
        }

        [HttpPost]
        public IActionResult Enroll(int courseId)
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            var currentUser = CurrentUser();
            var course = _courses.GetById(courseId);
            if (currentUser == null || course == null)
            {
                return RedirectToAction("Catalog");
            }

            if (_enrollments.Find(currentUser.Id, course.Id) == null)
            {
                var form = new EnrollmentFormViewModel();
                form.UserId = currentUser.Id;
                form.CourseId = course.Id;
                _enrollments.Add(EnrollmentMapper.ToEnrollment(form, DateTime.Now.ToString("dd.MM.yyyy")));
            }

            return RedirectToAction("MyCourses");
        }

        public IActionResult Progress()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "progress";
            var currentUser = CurrentUser();
            ViewBag.enrollmentList = currentUser == null ? new List<EnrollmentViewModel>() : MyEnrollmentList(currentUser);
            return View();
        }

        [HttpPost]
        public IActionResult SaveProgress(int id, int progress)
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            if (progress < 0)
            {
                progress = 0;
            }
            if (progress > 100)
            {
                progress = 100;
            }

            var enrollment = _enrollments.GetById(id);
            var currentUser = CurrentUser();
            if (enrollment != null && currentUser != null && enrollment.UserId == currentUser.Id)
            {
                enrollment.Progress = progress;
                _enrollments.Save();
            }

            return RedirectToAction("Progress");
        }

        public IActionResult Certificates()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "certificates";
            var currentUser = CurrentUser();
            var list = currentUser == null ? new List<EnrollmentViewModel>() : MyEnrollmentList(currentUser).Where(x => x.Progress >= 100).ToList();
            ViewBag.enrollmentList = list;
            ViewBag.studentName = currentUser == null ? "" : currentUser.Name;
            return View();
        }

        public IActionResult Announcements()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "announcements";
            ViewBag.newsList = _news.GetAll();
            return View();
        }

        public IActionResult Profile()
        {
            var blocked = Gate();
            if (blocked != null)
            {
                return blocked;
            }

            ViewBag.menu = "profile";
            var currentUser = CurrentUser();
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var myList = MyEnrollmentList(currentUser);
            ViewBag.profile = ProfileMapper.ToProfile(currentUser, myList.Count, myList.Count(x => x.Progress >= 100));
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
            var currentUser = CurrentUser();
            if (enrollment != null && currentUser != null && enrollment.UserId == currentUser.Id)
            {
                _enrollments.Delete(enrollment);
            }

            return RedirectToAction("MyCourses");
        }
    }
}
