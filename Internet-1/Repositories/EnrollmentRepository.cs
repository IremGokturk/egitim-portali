using Internet_1.Data;
using Internet_1.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories
{
    public class EnrollmentRepository
    {
        private readonly PortalContext _db;

        public EnrollmentRepository(PortalContext db)
        {
            _db = db;
        }

        public List<CourseEnrollment> GetAll()
        {
            return _db.CourseEnrollments.Include(x => x.User).Include(x => x.Course).OrderBy(x => x.User!.Name).ThenBy(x => x.Course!.Name).ToList();
        }

        public List<CourseEnrollment> GetByUserId(int userId)
        {
            return _db.CourseEnrollments.Include(x => x.Course).Where(x => x.UserId == userId).ToList();
        }

        public CourseEnrollment? GetById(int id)
        {
            return _db.CourseEnrollments.Include(x => x.User).Include(x => x.Course).FirstOrDefault(x => x.Id == id);
        }

        public CourseEnrollment? Find(int userId, int courseId)
        {
            return _db.CourseEnrollments.FirstOrDefault(x => x.UserId == userId && x.CourseId == courseId);
        }

        public int Count()
        {
            return _db.CourseEnrollments.Count();
        }

        public void Add(CourseEnrollment enrollment)
        {
            _db.CourseEnrollments.Add(enrollment);
            _db.SaveChanges();
        }

        public void Delete(CourseEnrollment enrollment)
        {
            _db.CourseEnrollments.Remove(enrollment);
            _db.SaveChanges();
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
