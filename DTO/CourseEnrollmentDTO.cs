using System.ComponentModel.DataAnnotations.Schema;
using TestAPI.Models;

namespace TestAPI.DTO
{
    public class CourseEnrollmentDTO
    {
        public int Id { get; set; }

        public string? ApplecationUserId { get; set; }

        public int? CourseId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;
    }
}
