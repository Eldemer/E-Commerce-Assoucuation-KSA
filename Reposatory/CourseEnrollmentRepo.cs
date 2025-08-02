using Microsoft.EntityFrameworkCore;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public class CourseEnrollmentRepo:ICourseEnrollment
    {
        private readonly ApplecationDbContext context;
        public CourseEnrollmentRepo(ApplecationDbContext _context)
        {
            context = _context;
        }

        public async Task<ICollection<CourseEnrollmentDTO>> GetAllAsync()
        {
            ICollection<CourseEnrollment> courseEnrollment = await context.CourseEnrollment.ToListAsync();
            ICollection<CourseEnrollmentDTO> ListDto = courseEnrollment.Select(s => new CourseEnrollmentDTO
            {
                Id=s.Id,
                CourseId = s.CourseId,
                ApplecationUserId = s.ApplecationUserId,
                EnrolledAt=s.EnrolledAt

            }).ToList();
            return ListDto;
        }


    }
}
