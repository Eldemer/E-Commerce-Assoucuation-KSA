using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Reposatory
{
    public class CourseFeedbackRepo:ICourseFeedback
    {
        private readonly ApplecationDbContext context;
        public CourseFeedbackRepo(ApplecationDbContext _context)
        {
            context=_context;   
        }

        public async Task<ICollection<CourseFeedbackDTO>> GetAllAsync()
        {
            ICollection<CourseFeedback> courseFeedback = await context.CourseFeedback.ToListAsync();
            ICollection<CourseFeedbackDTO> courseFeedbackDTOs = courseFeedback.
                Select(x => new CourseFeedbackDTO
                {
                    Id = x.Id,
                    Rate = x.Rate,
                    ApplecationUser = x.ApplecationUser,
                    ApplecationUserId = x.ApplecationUserId,
                    Comment = x.Comment,
                    Course = x.Course,
                    CourseId = x.CourseId,
                    RateAt = x.RateAt,
                }).ToList();


            //ICollection<CourseFeedbackDTO> courseFeedbackDTOs = new List<CourseFeedbackDTO>();
            //foreach (var item in courseFeedback)
            //{
            //    CourseFeedbackDTO courseFeedbackDTO = new CourseFeedbackDTO();
            //    courseFeedbackDTO.Id = item.Id; 
            //    courseFeedbackDTO.ApplecationUserId = item.ApplecationUserId;
            //    courseFeedbackDTO.ApplecationUser = item.ApplecationUser;
            //    courseFeedbackDTO.CourseId = item.CourseId;
            //    courseFeedbackDTO.Course = item.Course;
            //    courseFeedbackDTO.Rate = item.Rate;
            //    courseFeedbackDTO.RateAt = item.RateAt;
            //    courseFeedbackDTO.Comment = item.Comment;

            //    courseFeedbackDTOs.Add(courseFeedbackDTO);  
            //}
            return courseFeedbackDTOs;  
        }

        public async Task<CourseFeedbackDTO> GetByIdAsnc(int id)
        {
            CourseFeedback courseFeedback = await context.CourseFeedback.FindAsync(id);
            if (courseFeedback == null)
            {
                return null;
            }
            CourseFeedbackDTO course = new CourseFeedbackDTO
            {
                Id = courseFeedback.Id,
                Rate = courseFeedback.Rate,
                ApplecationUser = courseFeedback.ApplecationUser,
                ApplecationUserId = courseFeedback.ApplecationUserId,
                Comment = courseFeedback.Comment,
                CourseId = courseFeedback.CourseId,
                RateAt = courseFeedback.RateAt,
                Course = courseFeedback.Course

            };
            return course;  
        }


    }
}
