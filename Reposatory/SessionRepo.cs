using Azure;
using Microsoft.EntityFrameworkCore;
using TestAPI.DTO;
using TestAPI.Models;
namespace TestAPI.Reposatory
{
    public class SessionRepo : ISessionRepo
    {
        private readonly ApplecationDbContext context;
        public SessionRepo(ApplecationDbContext _context)
        {
            context = _context;
        }
        public async Task<ICollection <ListSessionDTO>> GetAllAsync()
        {
            ICollection<Session> sessionDB = await context.Session.
                Include(a=>a.Course).
                Include(s=>s.Attendances).
                Include(d=>d.Trainer).ToListAsync();
            ICollection<ListSessionDTO> ListDTO =sessionDB.Select(s=>new ListSessionDTO
            { 
                Id = s.Id,
                Attendances = s.Attendances,
                Course = s.Course,
                CourseId = s.CourseId,
                Date = s.Date,
                Location = s.Location,
                Trainer = s.Trainer,
                TrainerId=s.TrainerId           
            }).ToList();
            return ListDTO;           
        }

        public async Task<ListSessionDTO> GetByIdAsync(int id)
        {
            Session session = await context.Session.
                Include(a => a.Course).
                Include(s => s.Attendances).
                Include(d => d.Trainer).FirstOrDefaultAsync(s => s.Id == id);
            if (session == null)
            {
                return null;
            }
            ListSessionDTO dTO = new ListSessionDTO
            {
                Id = session.Id,
                Attendances = session.Attendances,
                Course = session.Course,
                CourseId = session.CourseId,
                Date = session.Date,
                Location = session.Location,
                Trainer = session.Trainer,
                TrainerId = session.TrainerId

            };
            return dTO;
        }

        public async Task<bool> AddAsync(ListSessionDTO fromreq)
        {
            if(fromreq  == null)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Session session= await context.Session.FirstOrDefaultAsync( s => s.Id == id);
            if(session==null)
            {
                return false ;
            }
            return  true ;
        }





    }
}
