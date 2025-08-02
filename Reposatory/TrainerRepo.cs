using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public class TrainerRepo:ITrainer
    {
        private readonly ApplecationDbContext context;
        public TrainerRepo(ApplecationDbContext _context)
        {
            context = _context;
        }

        public async Task<ICollection<ListTrainersDTO>> GetAllTrainer()
        {
            ICollection<Trainer> DB= context.Trainer.Include(t=>t.Courses).ToList();
            ICollection<ListTrainersDTO> ListDTO =DB.Select(d=>new ListTrainersDTO
            {
                Id = d.Id,
                Name = d.Name,
                Courses= d.Courses, 
            }).ToList();

            return ListDTO;
        }

        public async Task<TrainerDTO> GetByIdAsync(int id)
        {
            Trainer DB = await context.Trainer.
                Include(d=>d.Courses).
                FirstOrDefaultAsync(t=>t.Id == id);
            if (DB == null)
            {
                return null;
            }
            TrainerDTO DTO = new TrainerDTO();
            DTO.Id = DB.Id;
            DTO.Name=DB.Name;
            DTO.Courses=DB.Courses; 
            return DTO;
        }
        public async Task<bool> AddAsync(AddTrainerDTO TrainrFromReq)
        {
            if(TrainrFromReq.Name.Length<2)
            {
                return false;
            }
            Trainer trainer = new Trainer
            {
                Name = TrainrFromReq.Name
            };
            context.Add(trainer);
            context.SaveChanges();
            return true;                
        }

        public async Task<bool> UpdateAsync (int id, UpdateTrainerDTO updateTrainerDTO)
        {
            Trainer trainerDB = context.Trainer.FirstOrDefault(t => t.Id == id);
            if (trainerDB == null)
            {
                return false;
            }
            trainerDB.Name = updateTrainerDTO.Name;
            context.SaveChanges();
            return true;
        }


        public async Task<bool> DeleteAsync(int id )
        {
            Trainer DB = await context.Trainer.FirstOrDefaultAsync( t=>t.Id == id);   
            if(DB == null)
            {
                return false;    
            }
            context.Remove(DB);
            context.SaveChanges();
            return true;
        }




    }
}
