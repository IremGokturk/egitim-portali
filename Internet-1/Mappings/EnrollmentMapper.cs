using Internet_1.Models;
using Internet_1.ViewModels;

namespace Internet_1.Mappings
{
    public static class EnrollmentMapper
    {
        public static CourseEnrollment ToEnrollment(EnrollmentFormViewModel form, string enrollDate)
        {
            var enrollment = new CourseEnrollment();
            enrollment.UserId = form.UserId;
            enrollment.CourseId = form.CourseId;
            enrollment.EnrollDate = enrollDate;
            return enrollment;
        }

        public static EnrollmentViewModel ToViewModel(CourseEnrollment enrollment)
        {
            var item = new EnrollmentViewModel();
            item.Id = enrollment.Id;
            item.UserId = enrollment.UserId;
            item.CourseId = enrollment.CourseId;
            item.StudentName = enrollment.User == null ? "" : enrollment.User.Name;
            item.StudentEmail = enrollment.User == null ? "" : enrollment.User.Email;
            item.CourseName = enrollment.Course == null ? "" : enrollment.Course.Name;
            item.Category = enrollment.Course == null ? "" : enrollment.Course.Category;
            item.Level = enrollment.Course == null ? "" : enrollment.Course.Level;
            item.Duration = enrollment.Course == null ? "" : enrollment.Course.Duration;
            item.EnrollDate = enrollment.EnrollDate;
            item.Progress = enrollment.Progress;
            return item;
        }
    }
}
