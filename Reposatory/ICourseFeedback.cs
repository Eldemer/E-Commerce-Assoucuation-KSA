using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Collections;
using TestAPI.DTO;

namespace TestAPI.Reposatory
{
    public interface ICourseFeedback
    {
        public Task<ICollection<CourseFeedbackDTO>> GetAllAsync();
        public Task<CourseFeedbackDTO> GetByIdAsnc(int id);
    }
}
