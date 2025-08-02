using System.ComponentModel.DataAnnotations.Schema;
using TestAPI.Models;

namespace TestAPI.DTO
{
    public class GetAllDTO
    {
        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }

        [ForeignKey("Session")]
        public int? SessionId { get; set; }
        public Session Session { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
    public class GetAttendanceDTO
    {
        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }
        public ApplecationUser ApplecationUser { get; set; }

        [ForeignKey("Session")]
        public int? SessionId { get; set; }
        public Session Session { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

    public class AddAttendanceDTO
    {
        public int Id { get; set; }

        [ForeignKey("ApplecationUser")]
        public string? ApplecationUserId { get; set; }

        [ForeignKey("Session")]
        public int? SessionId { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

}
