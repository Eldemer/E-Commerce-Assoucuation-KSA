using Microsoft.AspNetCore.Identity;

namespace TestAPI.Models
{
    public class ApplecationUser:IdentityUser
    {
        public  string FullName { get; set; }
        public string Country { get; set; }
        public bool Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Mobile { get; set; }
        public DateTime SignedAt { get; set; } = DateTime.Now;

        public ICollection<CourseEnrollment> CourseEnrollments { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
        public ICollection<CourseFeedback> CourseFeedbacks { get; set; }

    }
}
