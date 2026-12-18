using Internet_1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Data
{
    public class PortalContext : IdentityDbContext<ApplicationUser>
    {
        public PortalContext(DbContextOptions<PortalContext> options) : base(options)
        {
        }

        public DbSet<AppUser> PortalUsers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>().ToTable("Users");

            builder.Entity<CourseEnrollment>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);

            builder.Entity<CourseEnrollment>()
                .HasOne(x => x.Course)
                .WithMany()
                .HasForeignKey(x => x.CourseId);

            builder.Entity<CourseEnrollment>()
                .HasIndex(x => new { x.UserId, x.CourseId })
                .IsUnique();
        }
    }
}
