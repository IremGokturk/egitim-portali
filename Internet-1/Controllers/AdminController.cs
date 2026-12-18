using Internet_1.Hubs;
using Internet_1.Mappings;
using Internet_1.Models;
using Internet_1.Repositories;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CourseRepository _courses;
        private readonly AnnouncementRepository _news;
        private readonly UserRepository _users;
        private readonly EnrollmentRepository _enrollments;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<PortalHub> _hub;

        public AdminController(
            CourseRepository courses,
            AnnouncementRepository news,
            UserRepository users,
            EnrollmentRepository enrollments,
            UserManager<ApplicationUser> userManager,
            IHubContext<PortalHub> hub)
        {
            _courses = courses;
            _news = news;
            _users = users;
            _enrollments = enrollments;
            _userManager = userManager;
            _hub = hub;
        }

        private bool IsAdmin()
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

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
            ViewBag.enrollCount = _enrollments.Count();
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
                var course = _courses.GetById(edit.Value);
                if (course != null)
                {
                    ViewBag.editCourse = course;
                    ViewBag.editForm = CourseMapper.ToForm(course);
                }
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

            _courses.Add(CourseMapper.ToCourse(form));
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

            var mapped = CourseMapper.ToCourse(form);
            course.Name = mapped.Name;
            course.Category = mapped.Category;
            course.Level = mapped.Level;
            course.Duration = mapped.Duration;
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

            foreach (var enrollment in _enrollments.GetAll().Where(x => x.CourseId == course.Id).ToList())
            {
                _enrollments.Delete(enrollment);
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
        public async Task<IActionResult> AddNews(string date, string text)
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
                date = DateTime.Now.ToString("dd.MM.yyyy");
            }

            var news = AnnouncementMapper.ToAnnouncement(date, text);
            _news.Add(news);
            await _hub.Clients.All.SendAsync("ReceiveAnnouncement", news.NewsDate, news.Text);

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

            var list = new List<UserListViewModel>();
            foreach (var user in _users.GetAll())
            {
                var names = new List<string>();
                foreach (var enrollment in _enrollments.GetByUserId(user.Id))
                {
                    if (enrollment.Course != null)
                    {
                        names.Add(enrollment.Course.Name);
                    }
                }

                list.Add(UserMapper.ToListItem(user, string.Join(", ", names)));
            }

            ViewBag.userList = list;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(int id, string role)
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

            if (role != "admin" && role != "user")
            {
                SayBad("Rol geçersiz.");
                return RedirectToAction("Users");
            }

            if (user.Role == "admin" && role == "user" && _users.CountByRole("admin") <= 1)
            {
                SayBad("Son yönetici hesabının rolü değiştirilemez.");
                return RedirectToAction("Users");
            }

            user.Role = role;
            _users.Save();

            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            if (identityUser != null)
            {
                var currentRoles = await _userManager.GetRolesAsync(identityUser);
                await _userManager.RemoveFromRolesAsync(identityUser, currentRoles);
                await _userManager.AddToRoleAsync(identityUser, role == "admin" ? "Admin" : "User");
            }

            SayOk("Rol güncellendi.");
            return RedirectToAction("Users");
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
        public async Task<IActionResult> DeleteUser(AppUser form)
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

            foreach (var enrollment in _enrollments.GetByUserId(user.Id))
            {
                _enrollments.Delete(enrollment);
            }

            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            if (identityUser != null)
            {
                await _userManager.DeleteAsync(identityUser);
            }

            _users.Delete(user);
            SayOk("Kullanıcı silindi.");
            return RedirectToAction("Users");
        }

        public IActionResult Enrollments()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var list = new List<EnrollmentViewModel>();
            foreach (var enrollment in _enrollments.GetAll())
            {
                list.Add(EnrollmentMapper.ToViewModel(enrollment));
            }

            ViewBag.enrollmentList = list;
            ViewBag.userList = _users.GetAll().Where(x => x.Role == "user").ToList();
            ViewBag.courseList = _courses.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult AddEnrollment(EnrollmentFormViewModel form)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var user = _users.GetById(form.UserId);
            var course = _courses.GetById(form.CourseId);
            if (user == null || course == null)
            {
                SayBad("Öğrenci veya kurs seçilmedi.");
                return RedirectToAction("Enrollments");
            }

            if (_enrollments.Find(user.Id, course.Id) != null)
            {
                SayBad("Bu öğrenci bu kursa zaten kayıtlı.");
                return RedirectToAction("Enrollments");
            }

            _enrollments.Add(EnrollmentMapper.ToEnrollment(form, DateTime.Now.ToString("dd.MM.yyyy")));
            SayOk("Kayıt eklendi.");
            return RedirectToAction("Enrollments");
        }

        [HttpPost]
        public IActionResult DeleteEnrollment(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

            var enrollment = _enrollments.GetById(id);
            if (enrollment != null)
            {
                _enrollments.Delete(enrollment);
                SayOk("Kayıt silindi.");
            }

            return RedirectToAction("Enrollments");
        }
    }
}
