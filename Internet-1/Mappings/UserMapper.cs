using Internet_1.Models;
using Internet_1.ViewModels;

namespace Internet_1.Mappings
{
    public static class UserMapper
    {
        public static AppUser ToUser(RegisterViewModel form)
        {
            var user = new AppUser();
            user.Name = form.FirstName + " " + form.LastName;
            user.Email = form.Email;
            user.Password = form.Password;
            user.Role = "user";
            return user;
        }

        public static UserListViewModel ToListItem(AppUser user, string courseNames)
        {
            var item = new UserListViewModel();
            item.Id = user.Id;
            item.Name = user.Name;
            item.Email = user.Email;
            item.Role = user.Role;
            item.CourseNames = courseNames;
            return item;
        }
    }
}
