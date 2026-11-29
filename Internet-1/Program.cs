using Internet_1.Data;
using Internet_1.Models;
using Internet_1.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "EducationPortal.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<AnnouncementRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddDbContext<PortalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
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
    var admin = db.Users.FirstOrDefault(x => x.Role == "admin");
    if (admin == null)
    {
        var newAdmin = new AppUser();
        newAdmin.Name = "Site Admin";
        newAdmin.Email = "admin@mail.com";
        newAdmin.Password = "1234";
        newAdmin.Role = "admin";
        db.Users.Add(newAdmin);
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
