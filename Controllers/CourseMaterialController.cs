using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseMaterialController : ControllerBase
    {
        private readonly ICourseMaterial repo;
        public CourseMaterialController(ICourseMaterial _repo)
        {
            repo = _repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ICollection<CourseMaterialDTO> s = await repo.GetAllAsync();
            if (s == null)
            {
                return NotFound();
            }
            return Ok(s);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            CourseMaterialDTO s = await repo.GetByIdAsync(id);
            if (s == null)
            {
                return NotFound("Id not Found");
            }
            return Ok(s);
        }

        [HttpPost("{id:int}")]
        public async Task<IActionResult> Add(CourseMaterialDTO fromreq)
        {
            bool s = await repo.AddAsync(fromreq);
            if (s == false)
            {
                return NotFound("Id not Found");
            }
            return CreatedAtAction(nameof(GetById), new { id = fromreq.Id }, fromreq);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CourseMaterialDTO fromreq)
        {
            bool s = await repo.UpdateAsync(id, fromreq);
            if (s == false)
            {
                return NotFound("Id not Found");
            }
            return CreatedAtAction(nameof(GetById), new { id = fromreq.Id }, fromreq);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool s = await repo.DeleteAsync(id);
            if (s == false)
            {
                return NotFound("Id not Found");
            }
            return NoContent();
        }


    }
}
