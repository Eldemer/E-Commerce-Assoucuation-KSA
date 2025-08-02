using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public interface ICourseMaterial
    {
        public Task<ICollection<CourseMaterialDTO>> GetAllAsync();
        public Task<CourseMaterialDTO> GetByIdAsync(int id);
        public Task<bool> AddAsync(CourseMaterialDTO o);
        public Task<bool> UpdateAsync(int id , CourseMaterialDTO o);
        public Task<bool> DeleteAsync(int id);
    }
}
