using Microsoft.EntityFrameworkCore;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public class CourseMaterialRepo: ICourseMaterial
    {
        private readonly ApplecationDbContext context;
        public CourseMaterialRepo(ApplecationDbContext _Contexet)
        {
            context= _Contexet; 
        }
        public async Task<ICollection<CourseMaterialDTO>> GetAllAsync()
        {
            ICollection <CourseMaterial> courseMaterials =await context.CourseMaterial.
                Include(c=>c.Course).ToListAsync();
            ICollection<CourseMaterialDTO> ListDTO = courseMaterials.Select(c => new CourseMaterialDTO
            {
                Id = c.Id,
                Name = c.Name,
                Course = c.Course,
                CourseId =c.CourseId,
                Location=c.Location
            }).ToList();
            return ListDTO; 
        }

        public async Task<CourseMaterialDTO> GetByIdAsync(int id)
        {
            CourseMaterial courseMaterial =await context.CourseMaterial.
                Include(c=>c.Course).FirstOrDefaultAsync(c => c.Id == id);
            if(courseMaterial==null)
            {
                return null;
            }
            CourseMaterialDTO courseMaterialDTO = new CourseMaterialDTO
            {
                Id = id,
                Name = courseMaterial.Name,
                Course = courseMaterial.Course,
                CourseId = courseMaterial.CourseId,
                Location = courseMaterial.Location
            };
            return courseMaterialDTO;
        }

        public async Task<bool> AddAsync(CourseMaterialDTO fromreq)
        {
            if(fromreq==null)
            {
                return false;
            }
            context.Add(fromreq);
            context.SaveChanges();
            return true;
        }
        public async Task<bool> UpdateAsync(int id, CourseMaterialDTO fromreq )
        {
            CourseMaterial  courseMaterial =await context.CourseMaterial.
                Include(c=>c.Course).FirstOrDefaultAsync(c => c.Id == id);
            if (fromreq == null || courseMaterial==null)
            {
                return false;
            }
            courseMaterial.Name = fromreq.Name;
            courseMaterial.Course = fromreq.Course;
            courseMaterial.Location = fromreq.Location;
            courseMaterial.CourseId = fromreq.CourseId;
            
            context.SaveChanges();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            CourseMaterial courseMaterial = await context.CourseMaterial.FindAsync(id);
            if(courseMaterial == null)
            {
                return false;
            }
            context.Remove(courseMaterial);
            context.SaveChanges();  
            return true;
        }
    }
}
