using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ISessionRepo repo;
        public SessionController(ISessionRepo _repo)
        {
            repo = _repo;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
          ICollection<ListSessionDTO> sessionDTOs =  await repo.GetAllAsync();
            if(sessionDTOs==null)
            {
                return BadRequest();
            }

            return Ok(sessionDTOs);    
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetId(int id)
        {
            ListSessionDTO a = await repo.GetByIdAsync(id);
            if(a==null)
            {
                return BadRequest("Id Is Invaled");    
            }
            return Ok(a);   
        }

        [HttpPost]
        public async Task<IActionResult> Add (ListSessionDTO fromreq )
        {
           bool x = await repo.AddAsync(fromreq);
            if (!x)
            {
                return BadRequest();
            }
            return CreatedAtAction(nameof(GetId), new { id=fromreq.Id},fromreq);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool x = await repo.DeleteAsync(id);
            if (!x)
            {
                return BadRequest();
            }
            return Created();
        }


    }
}
