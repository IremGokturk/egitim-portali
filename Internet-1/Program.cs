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
    options.AccessDeniedPath = "/Home/Login";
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

    if (db.PortalUsers.FirstOrDefault(x => x.Email == "irem@gmail") == null)
    {
        db.PortalUsers.Add(new AppUser
        {
            Name = "Irem Gok",
            Email = "irem@gmail",
            Password = "1234",
            Role = "user"
        });
        db.SaveChanges();
    }

    if (db.PortalUsers.FirstOrDefault(x => x.Email == "ayse@mail.com") == null)
    {
        db.PortalUsers.Add(new AppUser
        {
            Name = "Ayşe Demir",
            Email = "ayse@mail.com",
            Password = "1234",
            Role = "user"
        });
        db.SaveChanges();
    }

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

        var identityRole = portalUser.Role == "admin" ? "Admin" : "User";
        if (!userManager.IsInRoleAsync(identityUser, identityRole).GetAwaiter().GetResult())
        {
            userManager.AddToRoleAsync(identityUser, identityRole).GetAwaiter().GetResult();
        }
    }

    void EnrollIfMissing(string email, string courseName)
    {
        var student = db.PortalUsers.FirstOrDefault(x => x.Email == email);
        var course = db.Courses.FirstOrDefault(x => x.Name == courseName);
        if (student == null || course == null)
        {
            return;
        }

        if (db.CourseEnrollments.FirstOrDefault(x => x.UserId == student.Id && x.CourseId == course.Id) == null)
        {
            db.CourseEnrollments.Add(new CourseEnrollment
            {
                UserId = student.Id,
                CourseId = course.Id,
                EnrollDate = DateTime.Now.ToString("dd.MM.yyyy")
            });
            db.SaveChanges();
        }
    }

    EnrollIfMissing("ayse@mail.com", "Web Tasarım");
    EnrollIfMissing("irem@gmail", "Python Programlama");
    EnrollIfMissing("irem@gmail", "İngilizce Konuşma");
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
