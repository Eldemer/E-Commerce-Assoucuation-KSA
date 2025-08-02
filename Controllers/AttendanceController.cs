using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TestAPI.DTO;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendance repo;
        public AttendanceController(IAttendance _repo)
        {
            repo = _repo;   
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAttendance()
        {
            return Ok(await  repo.GetAllAsync());
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (await repo.GetByIdAsunc(id)==null)
            {
                return BadRequest("Id Is Not Valed ");
            }             
            return Ok(await repo.GetByIdAsunc(id));    
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddAttendanceDTO atenDTO)
        {
            if(await repo.AddAsync(atenDTO)==false)
            {
                return BadRequest();
            }

            return CreatedAtAction(nameof(GetById), new {id = atenDTO.Id} , atenDTO);            
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id )
        {
            if(await repo.DeleteAsync(id)==false)
            {
                return BadRequest("Id is not Valid");
            }
            return NoContent();
        }
    }
}
