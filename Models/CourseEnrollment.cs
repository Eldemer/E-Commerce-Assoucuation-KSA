using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPI.Models
{
    public class CourseEnrollment
    {
        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }

        [ForeignKey("Course")]
        public int? CourseId { get; set; }
        public Course Course { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;

    }
}
