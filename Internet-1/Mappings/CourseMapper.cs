using Internet_1.Models;
using Internet_1.ViewModels;

namespace Internet_1.Mappings
{
    public static class CourseMapper
    {
        public static Course ToCourse(CourseFormViewModel form)
        {
            var course = new Course();
            course.Id = form.Id;
            course.Name = form.Name;
            course.Category = form.Category;
            course.Level = form.Level;
            course.Duration = form.Duration;
            return course;
        }

        public static CourseFormViewModel ToForm(Course course)
        {
            var form = new CourseFormViewModel();
            form.Id = course.Id;
            form.Name = course.Name;
            form.Category = course.Category;
            form.Level = course.Level;
            form.Duration = course.Duration;
            return form;
        }

        public static CourseListViewModel ToListItem(Course course, bool isEnrolled)
        {
            var item = new CourseListViewModel();
            item.Id = course.Id;
            item.Name = course.Name;
            item.Category = course.Category;
            item.Level = course.Level;
            item.Duration = course.Duration;
            item.IsEnrolled = isEnrolled;
            return item;
        }
    }
}
