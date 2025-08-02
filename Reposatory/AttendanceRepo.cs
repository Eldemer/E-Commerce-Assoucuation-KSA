using Microsoft.EntityFrameworkCore;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public class AttendanceRepo:IAttendance
    {
        private readonly ApplecationDbContext context;
        public AttendanceRepo(ApplecationDbContext _context)
        {
            context = _context;
        }
        public async Task<ICollection<GetAllDTO>> GetAllAsync()
        {
            ICollection<Attendance> attendances =await context.Attendance.
                Include(a=>a.ApplecationUser).
                Include(s=>s.Session).ToArrayAsync();
            ICollection<GetAllDTO> ListDTO =attendances.Select(a=>new GetAllDTO
            {
                Id = a.Id,
                ApplecationUserId = a.ApplecationUserId,
                Date = a.Date,
                SessionId = a.SessionId,
                ApplecationUser = a.ApplecationUser,
                Session=a.Session
            }).ToList();

            return ListDTO; 
        }

        public async Task<GetAttendanceDTO> GetByIdAsunc(int id)
        {
            Attendance attendanceDB = await context.Attendance.
                FirstOrDefaultAsync(a=>a.Id==id);
            if( attendanceDB==null)
            {
                return null;
            }
            GetAttendanceDTO AtenDTO = new GetAttendanceDTO
            { 
                Id = attendanceDB.Id,
                Date = attendanceDB.Date,
                SessionId = attendanceDB.SessionId,
                ApplecationUser= attendanceDB.ApplecationUser,
                Session=attendanceDB.Session,
            };

            return AtenDTO;
        }

        public async Task<bool> AddAsync (AddAttendanceDTO addAttendanceDTO )
        {
            if(addAttendanceDTO==null)
            {
                return false;
            }
            Attendance attendanceDB = new Attendance
            {
                Date = addAttendanceDTO.Date,
                SessionId = addAttendanceDTO.SessionId,
                ApplecationUserId = addAttendanceDTO.ApplecationUserId
            };
            context.Add(attendanceDB);
            context.SaveChanges();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Attendance attendance = await context.Attendance.
                FirstOrDefaultAsync(a=>a.Id==id);
            if(attendance==null)
            {
                return false;
            }
            context.Remove(attendance);
            context.SaveChanges();
            return true;
        }

    }
}
