using TestAPI.DTO;

namespace TestAPI.Reposatory
{
    public interface IAttendance
    {
        public Task<ICollection<GetAllDTO>> GetAllAsync();
        public Task<GetAttendanceDTO> GetByIdAsunc(int id);
        public Task<bool> AddAsync(AddAttendanceDTO addAttendanceDTO);
        public Task<bool> DeleteAsync(int id);
    }
}
