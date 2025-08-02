using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPI.Models
{
    public class CourseMaterial
    {
        public int Id { get; set; }
        public int Name { get; set; }
        public string Location { get; set; }

        [ForeignKey("Course")]
        public int? CourseId { get; set; }
        public Course Course { get; set; }

    }
}
