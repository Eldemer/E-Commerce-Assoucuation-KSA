using System.ComponentModel.DataAnnotations;

namespace TestAPI.DTO
{
    public class AddTrainerDTO
    {
        public int Id { get; set; }
        [Required]
        public string  Name { get; set; }
    }
}
