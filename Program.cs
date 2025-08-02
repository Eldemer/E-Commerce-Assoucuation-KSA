using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TestAPI.Models;
using TestAPI.Reposatory;

namespace TestAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            builder.Services.AddDbContext<ApplecationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });

            builder.Services.AddIdentity<ApplecationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplecationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddScoped<ITrainer, TrainerRepo>();
            builder.Services.AddScoped<IAttendance, AttendanceRepo>();
            builder.Services.AddScoped<ICourseFeedback, CourseFeedbackRepo>();
            builder.Services.AddScoped<ISessionRepo, SessionRepo>();
            builder.Services.AddScoped<ICourseMaterial, CourseMaterialRepo>();
            builder.Services.AddScoped<ICourseEnrollment, CourseEnrollmentRepo>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ✅ إنشاء الأدوار تلقائيًا
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roles = { "USER", "ADMIN" }; // ضيف الأدوار اللي محتاجها
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
