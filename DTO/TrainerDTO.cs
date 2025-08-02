using TestAPI.Models;

namespace TestAPI.DTO
{
    public class TrainerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
