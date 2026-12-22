using Internet_1.Models;
using Internet_1.ViewModels;

namespace Internet_1.Mappings
{
    public static class ProfileMapper
    {
        public static ProfileViewModel ToProfile(AppUser user, int courseCount, int completedCount)
        {
            var item = new ProfileViewModel();
            item.Name = user.Name;
            item.Email = user.Email;
            item.Role = user.Role;
            item.CourseCount = courseCount;
            item.CompletedCount = completedCount;
            return item;
        }
    }
}
