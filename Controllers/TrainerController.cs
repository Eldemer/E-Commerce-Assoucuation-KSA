using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Models;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly ITrainer repo;
        public TrainerController(ITrainer _repo)
        {
            repo = _repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ICollection<ListTrainersDTO> x =  await repo.GetAllTrainer();
            return Ok(x);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            TrainerDTO trainer =await repo.GetByIdAsync(id);
            if (trainer == null)
            {
                return BadRequest();
            }
            return Ok(trainer);    
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddTrainerDTO addTrainerDTO)
        {
            if(await repo.AddAsync(addTrainerDTO) ==false)
            {
                return BadRequest();
            }
            return CreatedAtAction(nameof(GetById),new { id=addTrainerDTO.Id},addTrainerDTO);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id , UpdateTrainerDTO updateTrainerDTO)
        {
            if(await repo.UpdateAsync(id,updateTrainerDTO)==false)
            {
                return BadRequest();
            }
            return NoContent(); 
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if(await repo.DeleteAsync(id)==false)
            {
                return BadRequest();
            }
            return NoContent();
        }




    }
}
