using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseFeedbackController : ControllerBase
    {
        private readonly ICourseFeedback repo;
        public CourseFeedbackController(ICourseFeedback _repo)
        {
            repo=_repo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
           ICollection<CourseFeedbackDTO> x = await repo.GetAllAsync();

            return Ok(x);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            CourseFeedbackDTO DTO = await repo.GetByIdAsnc(id);
            if(DTO == null)
            {
                return BadRequest("Is is not valud");
            }
            return Ok(DTO);
        }
    
    }
}
