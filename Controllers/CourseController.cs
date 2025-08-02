using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ApplecationDbContext context;
        public CourseController(ApplecationDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult GetAllCourse()
        {
            ICollection<Course> courseDB = context.Course.Include(t=>t.Trainer)
                .Include(e=>e.CourseEnrollments).ToList();
            ICollection<GetCourses>corsesDTO =courseDB.Select(c => new GetCourses
            { 
                Id = c.Id,
                Name = c.Name,
                Disc=c.Disc,    
                Hours=c.Hours,
                TrainerId = c.TrainerId,
                CourseEnrollments = c.CourseEnrollments
            }).ToList();

            return Ok(corsesDTO);
        }

        [HttpGet("{id:int}")]
        public async Task <IActionResult> GetCourseById(int id)
        {
            Course corseDB =  await context.Course.Include(t=>t.Trainer)
                .Include(e=>e.CourseEnrollments).FirstOrDefaultAsync(c=>c.Id==id);
            if(corseDB==null)
            {
                return BadRequest("Id Is Not Found");
            }

            GetCourses CourseDTO = new GetCourses 
            {
                Id = corseDB.Id,
                Name = corseDB.Name,
                Disc = corseDB.Disc,
                Hours=corseDB.Hours,
                Trainer=corseDB.Trainer,
                TrainerId=corseDB.TrainerId,
                CourseEnrollments=corseDB.CourseEnrollments                
            };

            return Ok(CourseDTO);
        }

        [HttpPost]
        public IActionResult Add ( GetCourses getCourses)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
                Course courseDB = new Course
                {
                    Name = getCourses.Name,
                    Disc = getCourses.Disc,
                    CourseEnrollments = getCourses.CourseEnrollments,
                    CourseFeedbacks = getCourses.CourseFeedbacks,
                    CourseMaterials = getCourses.CourseMaterials,
                    Hours = getCourses.Hours,
                    Sessions = getCourses.Sessions,
                    Trainer = getCourses.Trainer,
                    TrainerId = getCourses.TrainerId,
                };
                context.Add(courseDB);
                context.SaveChanges();
                return CreatedAtAction(nameof (GetCourseById),new { id=courseDB.Id},courseDB);                      

        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id , GetCourses getCourses)
        {
            Course courseDB = await context.Course.FindAsync(id);
            if (courseDB == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            courseDB.Name = getCourses.Name;
            courseDB.CourseMaterials = getCourses.CourseMaterials;
            courseDB.Trainer = getCourses.Trainer;
            courseDB.CourseEnrollments= getCourses.CourseEnrollments;
            courseDB.Hours = getCourses.Hours;
            courseDB.Disc = getCourses.Disc;
            courseDB.CourseFeedbacks = getCourses.CourseFeedbacks;  
            courseDB.Sessions = getCourses.Sessions;
            courseDB.TrainerId = getCourses.TrainerId;  
            context.Update(courseDB);
            context.SaveChanges();                       

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            Course courseDB=await context.Course.FindAsync(id);
            if (courseDB==null)
            {
                return BadRequest();    
            }
            context.Remove(courseDB);
            context.SaveChanges();
            return NoContent();
        }



    }
}
