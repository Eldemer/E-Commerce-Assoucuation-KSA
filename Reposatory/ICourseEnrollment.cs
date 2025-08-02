using TestAPI.DTO;

namespace TestAPI.Reposatory
{
    public interface ICourseEnrollment
    {
        public Task<ICollection<CourseEnrollmentDTO>> GetAllAsync();
    }
}
