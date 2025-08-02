using System.ComponentModel.DataAnnotations.Schema;
using TestAPI.Models;

namespace TestAPI.DTO
{
    public class CourseMaterialDTO
    {
        public int Id { get; set; }
        public int Name { get; set; }
        public string Location { get; set; }

        [ForeignKey("Course")]
        public int? CourseId { get; set; }

        public Course Course { get; set; }
    }
}
