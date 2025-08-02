using TestAPI.DTO;

namespace TestAPI.Reposatory
{
    public interface ISessionRepo
    {
        public Task<ICollection<ListSessionDTO>> GetAllAsync();
        public Task<ListSessionDTO> GetByIdAsync(int id);
        public Task<bool> AddAsync(ListSessionDTO obj);
        public Task<bool> DeleteAsync(int id);  


    }
}
