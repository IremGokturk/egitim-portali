using Internet_1.Data;
using Internet_1.Models;

namespace Internet_1.Repositories
{
    public class AnnouncementRepository
    {
        private readonly PortalContext _db;

        public AnnouncementRepository(PortalContext db)
        {
            _db = db;
        }

        public List<Announcement> GetAll()
        {
            return _db.Announcements.ToList();
        }

        public Announcement? GetById(int id)
        {
            return _db.Announcements.FirstOrDefault(x => x.Id == id);
        }

        public int Count()
        {
            return _db.Announcements.Count();
        }

        public void Add(Announcement news)
        {
            _db.Announcements.Add(news);
            _db.SaveChanges();
        }

        public void Delete(Announcement news)
        {
            _db.Announcements.Remove(news);
            _db.SaveChanges();
        }
    }
}
