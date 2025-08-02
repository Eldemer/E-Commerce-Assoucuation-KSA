using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPI.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Disc { get; set; }
        public int Hours { get; set; }

        [ForeignKey("Trainer")]
        public int? TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public ICollection<CourseEnrollment> CourseEnrollments { get; set; }
        public ICollection<CourseMaterial> CourseMaterials { get; set; }
        public ICollection<Session> Sessions { get; set; }
        public ICollection<CourseFeedback> CourseFeedbacks { get; set; }


    }
}
