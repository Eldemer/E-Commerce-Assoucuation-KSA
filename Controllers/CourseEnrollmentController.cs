using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Reposatory;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseEnrollmentController : ControllerBase
    {
        private readonly ICourseEnrollment repo;
        public CourseEnrollmentController(ICourseEnrollment _repo)
        {
            repo=_repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
           ICollection<CourseEnrollmentDTO> x = await repo.GetAllAsync();
            if (x == null)
            {
                return BadRequest();
            }
            return Ok(x);
        }
    }
}
