using System.ComponentModel.DataAnnotations.Schema;
using TestAPI.Models;

namespace TestAPI.DTO
{
    public class ListSessionDTO
    {
        public int Id { get; set; }

        [ForeignKey("Trainer")]
        public int? TrainerId { get; set; }
        public Trainer Trainer { get; set; }

        [ForeignKey("Course")]
        public int? CourseId { get; set; }
        public Course Course { get; set; }

        public string Location { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public ICollection<Attendance> Attendances { get; set; }
    }
}
