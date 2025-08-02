using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TestAPI.Models;

namespace TestAPI.DTO
{
    public class CourseFeedbackDTO
    {

        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }

        [ForeignKey("Course")]
        public int? CourseId { get; set; }
        public Course Course { get; set; }

        [Range(1, 5)]
        public int Rate { get; set; }
        public string Comment { get; set; }
        public DateTime RateAt { get; set; } = DateTime.Now;


    }
}
