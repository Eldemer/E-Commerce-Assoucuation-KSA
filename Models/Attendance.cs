using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPI.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]        
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }

        [ForeignKey("Session")]
        public int ?SessionId { get; set; }
        public Session Session { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
