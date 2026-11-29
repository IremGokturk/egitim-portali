using Internet_1.Models;
using Internet_1.Repositories;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Controllers
{
    public class AdminController : Controller
    {
        private readonly CourseRepository _courses;
        private readonly AnnouncementRepository _news;
        private readonly UserRepository _users;

        public AdminController(CourseRepository courses, AnnouncementRepository news, UserRepository users)
        {
            _courses = courses;
            _news = news;
            _users = users;
        }

        private bool IsAdmin()
        {
            if (HttpContext.Session.GetString("role") != "admin")
            {
                return false;
            }

            return true;
        }

        private void SayOk(string text)
        {
            TempData["ok"] = text;
        }

        private void SayBad(string text)
        {
            TempData["bad"] = text;
        }

        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.courseList = _courses.GetAll();
            ViewBag.courseCount = _courses.Count();
            ViewBag.newsCount = _news.Count();
            ViewBag.memberCount = _users.CountByRole("user");
            ViewBag.totalCount = _users.Count();
            return View();
        }

        public IActionResult Courses(int? edit)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.courseList = _courses.GetAll();
            if (edit != null)
            {
                ViewBag.editCourse = _courses.GetById(edit.Value);
            }

            return View();
        }

        [HttpPost]
        public IActionResult AddCourse(CourseFormViewModel form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            if (form.Name == null || form.Name == "" || form.Category == null || form.Category == "" || form.Level == null || form.Level == "" || form.Duration == null || form.Duration == "")
            {
                SayBad("Kurs adı, kategori ve seviye boş olamaz.");
                ViewBag.courseList = _courses.GetAll();
                return View("Courses");
            }

            var course = new Course();
            course.Name = form.Name;
            course.Category = form.Category;
            course.Level = form.Level;
            course.Duration = form.Duration;
            _courses.Add(course);

            SayOk("Kurs eklendi.");
            return RedirectToAction("Courses");
        }

        [HttpPost]
        public IActionResult UpdateCourse(CourseFormViewModel form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var course = _courses.GetById(form.Id);
            if (course == null)
            {
                SayBad("Kurs bulunamadı.");
                return RedirectToAction("Courses");
            }

            if (form.Name == null || form.Name == "" || form.Category == null || form.Category == "" || form.Level == null || form.Level == "" || form.Duration == null || form.Duration == "")
            {
                SayBad("Kurs adı, kategori ve seviye boş olamaz.");
                ViewBag.courseList = _courses.GetAll();
                ViewBag.editCourse = course;
                return View("Courses");
            }

            course.Name = form.Name;
            course.Category = form.Category;
            course.Level = form.Level;
            course.Duration = form.Duration;
            _courses.Save();

            SayOk("Kurs güncellendi.");
            return RedirectToAction("Courses");
        }

        public IActionResult DeleteCourse(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var course = _courses.GetById(id);
            if (course == null)
            {
                SayBad("Kurs bulunamadı.");
                return RedirectToAction("Courses");
            }

            return View(course);
        }
        [HttpPost]
        public IActionResult DeleteCourse(Course form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }
            var course = _courses.GetById(form.Id);
            if (course == null)
            {
                SayBad("Kurs bulunamadı.");
                return RedirectToAction("Courses");
            }
            _courses.Delete(course);
            SayOk("Kurs silindi.");
            return RedirectToAction("Courses");
        }
        public IActionResult Announcements()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.newsList = _news.GetAll();
            return View();
        }

        public IActionResult SearchCourses(string? text)
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            var list = _courses.Search(text);
            return Json(list);
        }

        [HttpPost]
        public IActionResult AddNews(string date, string text)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            if (text == null || text == "")
            {
                SayBad("Duyuru yazısı boş olamaz.");
                ViewBag.newsList = _news.GetAll();
                return View("Announcements");
            }

            if (date == null || date == "")
            {
                date = "16.11.2026";
            }

            var news = new Announcement();
            news.NewsDate = date;
            news.Text = text;
            news.Color = "primary";
            _news.Add(news);

            SayOk("Duyuru eklendi.");
            return RedirectToAction("Announcements");
        }

        public IActionResult DeleteNews(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var news = _news.GetById(id);
            if (news == null)
            {
                SayBad("Duyuru bulunamadı.");
                return RedirectToAction("Announcements");
            }

            return View(news);
        }
        [HttpPost]
        public IActionResult DeleteNews(Announcement form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }
            var news = _news.GetById(form.Id);
            if (news == null)
            {
                SayBad("Duyuru bulunamadı.");
                return RedirectToAction("Announcements");
            }
            _news.Delete(news);
            SayOk("Duyuru silindi.");
            return RedirectToAction("Announcements");
        }
        public IActionResult Users()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.userList = _users.GetAll();
            return View();
        }

        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var user = _users.GetById(id);
            if (user == null)
            {
                SayBad("Kullanıcı bulunamadı.");
                return RedirectToAction("Users");
            }

            if (user.Role == "admin")
            {
                SayBad("Yönetici hesabı silinemez.");
                return RedirectToAction("Users");
            }

            return View(user);
        }
        [HttpPost]
        public IActionResult DeleteUser(AppUser form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }
            var user = _users.GetById(form.Id);
            if (user == null)
            {
                SayBad("Kullanıcı bulunamadı.");
                return RedirectToAction("Users");
            }
            if (user.Role == "admin")
            {
                SayBad("Yönetici hesabı silinemez.");
                return RedirectToAction("Users");
            }
            _users.Delete(user);
            SayOk("Kullanıcı silindi.");
            return RedirectToAction("Users");
        }
    }
}
