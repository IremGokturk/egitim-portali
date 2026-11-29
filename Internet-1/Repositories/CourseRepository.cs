using Internet_1.Data;
using Internet_1.Models;

namespace Internet_1.Repositories
{
    public class CourseRepository
    {
        private readonly PortalContext _db;

        public CourseRepository(PortalContext db)
        {
            _db = db;
        }

        public List<Course> GetAll()
        {
            return _db.Courses.ToList();
        }

        public Course? GetById(int id)
        {
            return _db.Courses.FirstOrDefault(x => x.Id == id);
        }

        public List<Course> Search(string? text)
        {
            if (text == null || text == "")
            {
                return GetAll();
            }

            return _db.Courses.Where(x => x.Name.Contains(text)).ToList();
        }

        public int Count()
        {
            return _db.Courses.Count();
        }

        public void Add(Course course)
        {
            _db.Courses.Add(course);
            _db.SaveChanges();
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        public void Delete(Course course)
        {
            _db.Courses.Remove(course);
            _db.SaveChanges();
        }
    }
}
