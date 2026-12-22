using Internet_1.Data;
using Internet_1.Hubs;
using Internet_1.Models;
using Internet_1.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "EducationPortal.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddDbContext<PortalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
    .AddEntityFrameworkStores<PortalContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Login";
    options.LogoutPath = "/Home/Logout";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.ReturnUrlParameter = "returnUrl";
    options.Cookie.Name = "EducationPortal.Identity";
    options.Cookie.HttpOnly = true;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToLogout = context =>
    {
        context.Response.Redirect("/Home/Login");
        return Task.CompletedTask;
    };
});
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<AnnouncementRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EnrollmentRepository>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PortalContext>();
    db.Database.EnsureCreated();

    var creator = db.Database.GetService<IRelationalDatabaseCreator>();
    if (!creator.HasTables())
    {
        creator.CreateTables();
    }

    PortalSchema.EnsureExtraTables(db);

    var admin = db.PortalUsers.FirstOrDefault(x => x.Role == "admin");
    if (admin == null)
    {
        var newAdmin = new AppUser();
        newAdmin.Name = "Site Admin";
        newAdmin.Email = "admin@mail.com";
        newAdmin.Password = "1234";
        newAdmin.Role = "admin";
        db.PortalUsers.Add(newAdmin);
        db.SaveChanges();
    }

    var oldIremUser = db.PortalUsers.FirstOrDefault(x => x.Email == "irem@gmail");
    var iremUser = db.PortalUsers.FirstOrDefault(x => x.Email == "irem@gmail.com");
    if (oldIremUser != null && iremUser == null)
    {
        oldIremUser.Email = "irem@gmail.com";
        db.SaveChanges();
        iremUser = oldIremUser;
    }

    if (iremUser == null)
    {
        db.PortalUsers.Add(new AppUser
        {
            Name = "İrem Göktürk",
            Email = "irem@gmail.com",
            Password = "1234",
            Role = "user"
        });
        db.SaveChanges();
        iremUser = db.PortalUsers.FirstOrDefault(x => x.Email == "irem@gmail.com");
    }

    if (iremUser != null && iremUser.Name != "İrem Göktürk")
    {
        iremUser.Name = "İrem Göktürk";
        db.SaveChanges();
    }

    void AddStudentIfMissing(string name, string email)
    {
        if (db.PortalUsers.FirstOrDefault(x => x.Email == email) == null)
        {
            db.PortalUsers.Add(new AppUser
            {
                Name = name,
                Email = email,
                Password = "1234",
                Role = "user"
            });
            db.SaveChanges();
        }
    }

    AddStudentIfMissing("Ayşe Demir", "ayse@mail.com");
    AddStudentIfMissing("Mehmet Kaya", "mehmet@mail.com");
    AddStudentIfMissing("Elif Yılmaz", "elif@mail.com");
    AddStudentIfMissing("Can Öztürk", "can@mail.com");
    AddStudentIfMissing("Zeynep Arslan", "zeynep@mail.com");
    AddStudentIfMissing("Burak Şahin", "burak@mail.com");
    AddStudentIfMissing("Selin Aydın", "selin@mail.com");
    AddStudentIfMissing("Emre Çelik", "emre@mail.com");
    AddStudentIfMissing("Deniz Koç", "deniz@mail.com");
    AddStudentIfMissing("Merve Aksoy", "merve@mail.com");

    void AddCourseIfMissing(string name, string category, string level, string duration)
    {
        if (db.Courses.FirstOrDefault(x => x.Name == name) == null)
        {
            db.Courses.Add(new Course
            {
                Name = name,
                Category = category,
                Level = level,
                Duration = duration
            });
            db.SaveChanges();
        }
    }

    AddCourseIfMissing("Web Tasarım", "Yazılım", "Başlangıç", "8 Hafta");
    AddCourseIfMissing("Python Programlama", "Yazılım", "Orta", "10 Hafta");
    AddCourseIfMissing("İngilizce Konuşma", "Yabancı Dil", "Başlangıç", "12 Hafta");
    AddCourseIfMissing("Matematik Temelleri", "Matematik", "İleri", "6 Hafta");
    AddCourseIfMissing("Grafik Tasarım Atölyesi", "Sanat ve Tasarım", "Orta", "7 Hafta");
    AddCourseIfMissing("Veri Bilimine Giriş", "Yazılım", "İleri", "9 Hafta");

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    if (!roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
    {
        roleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();
    }
    if (!roleManager.RoleExistsAsync("User").GetAwaiter().GetResult())
    {
        roleManager.CreateAsync(new IdentityRole("User")).GetAwaiter().GetResult();
    }

    var oldIdentityUser = userManager.FindByEmailAsync("irem@gmail").GetAwaiter().GetResult();
    var newIdentityUser = userManager.FindByEmailAsync("irem@gmail.com").GetAwaiter().GetResult();
    if (oldIdentityUser != null && newIdentityUser == null)
    {
        userManager.SetEmailAsync(oldIdentityUser, "irem@gmail.com").GetAwaiter().GetResult();
        userManager.SetUserNameAsync(oldIdentityUser, "irem@gmail.com").GetAwaiter().GetResult();
    }

    foreach (var portalUser in db.PortalUsers.ToList())
    {
        var identityUser = userManager.FindByEmailAsync(portalUser.Email).GetAwaiter().GetResult();
        if (identityUser == null)
        {
            identityUser = new ApplicationUser();
            identityUser.UserName = portalUser.Email;
            identityUser.Email = portalUser.Email;
            identityUser.FullName = portalUser.Name;
            identityUser.EmailConfirmed = true;
            var created = userManager.CreateAsync(identityUser, portalUser.Password).GetAwaiter().GetResult();
            if (!created.Succeeded)
            {
                continue;
            }
        }
        else if (identityUser.FullName != portalUser.Name)
        {
            identityUser.FullName = portalUser.Name;
            userManager.UpdateAsync(identityUser).GetAwaiter().GetResult();
        }

        var identityRole = portalUser.Role == "admin" ? "Admin" : "User";
        if (!userManager.IsInRoleAsync(identityUser, identityRole).GetAwaiter().GetResult())
        {
            userManager.AddToRoleAsync(identityUser, identityRole).GetAwaiter().GetResult();
        }
    }

    void EnrollIfMissing(string email, string courseName, string enrollDate, int progress)
    {
        var student = db.PortalUsers.FirstOrDefault(x => x.Email == email);
        var course = db.Courses.FirstOrDefault(x => x.Name == courseName);
        if (student == null || course == null)
        {
            return;
        }

        var enrollment = db.CourseEnrollments.FirstOrDefault(x => x.UserId == student.Id && x.CourseId == course.Id);
        if (enrollment == null)
        {
            db.CourseEnrollments.Add(new CourseEnrollment
            {
                UserId = student.Id,
                CourseId = course.Id,
                EnrollDate = enrollDate,
                Progress = progress
            });
            db.SaveChanges();
        }
        else if (enrollment.Progress == 0 && progress > 0)
        {
            enrollment.Progress = progress;
            db.SaveChanges();
        }
    }

    EnrollIfMissing("ayse@mail.com", "Web Tasarım", "03.11.2026", 100);
    EnrollIfMissing("ayse@mail.com", "Python Programlama", "12.11.2026", 45);
    EnrollIfMissing("irem@gmail.com", "Python Programlama", "05.11.2026", 70);
    EnrollIfMissing("irem@gmail.com", "İngilizce Konuşma", "18.11.2026", 35);
    EnrollIfMissing("irem@gmail.com", "Web Tasarım", "18.12.2026", 100);
    EnrollIfMissing("mehmet@mail.com", "Python Programlama", "07.11.2026", 55);
    EnrollIfMissing("mehmet@mail.com", "Matematik Temelleri", "21.11.2026", 20);
    EnrollIfMissing("elif@mail.com", "İngilizce Konuşma", "04.11.2026", 80);
    EnrollIfMissing("elif@mail.com", "Web Tasarım", "16.11.2026", 100);
    EnrollIfMissing("can@mail.com", "Matematik Temelleri", "09.11.2026", 15);
    EnrollIfMissing("zeynep@mail.com", "Web Tasarım", "02.11.2026", 60);
    EnrollIfMissing("zeynep@mail.com", "Grafik Tasarım Atölyesi", "14.11.2026", 100);
    EnrollIfMissing("burak@mail.com", "Veri Bilimine Giriş", "11.11.2026", 25);
    EnrollIfMissing("selin@mail.com", "İngilizce Konuşma", "06.11.2026", 90);
    EnrollIfMissing("selin@mail.com", "Grafik Tasarım Atölyesi", "19.11.2026", 40);
    EnrollIfMissing("emre@mail.com", "Web Tasarım", "08.11.2026", 100);
    EnrollIfMissing("emre@mail.com", "Matematik Temelleri", "20.11.2026", 30);
    EnrollIfMissing("deniz@mail.com", "Python Programlama", "10.11.2026", 50);
    EnrollIfMissing("deniz@mail.com", "Veri Bilimine Giriş", "22.11.2026", 10);
    EnrollIfMissing("merve@mail.com", "Grafik Tasarım Atölyesi", "13.11.2026", 75);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHub<PortalHub>("/portalHub");

app.Run();
