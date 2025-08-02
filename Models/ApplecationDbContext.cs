using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TestAPI.Models
{
    public class ApplecationDbContext:IdentityDbContext<ApplecationUser>
    {
        public ApplecationDbContext(DbContextOptions<ApplecationDbContext> options) : base(options) 
        {
        }

        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollment { get; set; }
        public DbSet<CourseMaterial> CourseMaterial { get; set; }
        public DbSet<CourseFeedback> CourseFeedback { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Trainer> Trainer { get; set; }



    }
}
