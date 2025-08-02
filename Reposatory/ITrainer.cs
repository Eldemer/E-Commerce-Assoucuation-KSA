using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public interface ITrainer
    {
        public Task<ICollection<ListTrainersDTO>> GetAllTrainer();
        public Task <TrainerDTO> GetByIdAsync(int id);
        public Task<bool> AddAsync(AddTrainerDTO TrainrFromReq);
        public Task<bool> UpdateAsync(int id, UpdateTrainerDTO updateTrainerDTO);
        public Task<bool> DeleteAsync(int id);

    }
}
