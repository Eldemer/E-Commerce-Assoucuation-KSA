using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPI.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }
        public string Name { get; set; }
        public ICollection<Course> Courses { get; set; }
        public ICollection<Session> Sessions { get; set; }

    }
}
