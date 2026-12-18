using Internet_1.Data;
using Internet_1.Models;

namespace Internet_1.Repositories
{
    public class UserRepository
    {
        private readonly PortalContext _db;

        public UserRepository(PortalContext db)
        {
            _db = db;
        }

        public List<AppUser> GetAll()
        {
            return _db.PortalUsers.ToList();
        }

        public AppUser? GetById(int id)
        {
            return _db.PortalUsers.FirstOrDefault(x => x.Id == id);
        }

        public AppUser? FindByEmail(string email)
        {
            return _db.PortalUsers.FirstOrDefault(x => x.Email == email);
        }

        public AppUser? FindByEmailAndPassword(string email, string password)
        {
            return _db.PortalUsers.FirstOrDefault(x => x.Email == email && x.Password == password);
        }

        public int Count()
        {
            return _db.PortalUsers.Count();
        }

        public int CountByRole(string role)
        {
            return _db.PortalUsers.Count(x => x.Role == role);
        }

        public void Add(AppUser user)
        {
            _db.PortalUsers.Add(user);
            _db.SaveChanges();
        }

        public void Delete(AppUser user)
        {
            _db.PortalUsers.Remove(user);
            _db.SaveChanges();
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
