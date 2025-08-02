using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplecationUserController : ControllerBase
    {
        private readonly UserManager<ApplecationUser> userManager;
        public ApplecationUserController(UserManager<ApplecationUser> _usermanger)
        {
            userManager = _usermanger;
        }


        [HttpGet]
        public IActionResult GetAllUsers()
        {

            ICollection<ApplecationUser> users = userManager.Users.ToList();
            ICollection<GetUsers> UsersDTO = users.Select(user=>new GetUsers
            { 
                Id = user.Id,
                FullName = user.FullName,
                Email=user.Email,
                Country = user.Country,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                Mobile = user.Mobile,
                SignedAt=user.SignedAt
            
            }).ToList();
            
            return Ok(UsersDTO);    
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(string id)
        {
            ApplecationUser UserDB = userManager.Users.FirstOrDefault(u => u.Id == id);
            if (UserDB == null)
            {
                return BadRequest("Id is Not Found !!");
            }

            GetUsers userDTO = new GetUsers
            { 
                Id = UserDB.Id,
                FullName = UserDB.FullName,
                Country = UserDB.Country,
                Gender = UserDB.Gender,
                DateOfBirth=UserDB.DateOfBirth,
                Email = UserDB.Email,
                Mobile = UserDB.Mobile,
                SignedAt=UserDB.SignedAt 
            
            };
            
            return Ok(userDTO); 

        }

        [HttpDelete("{id}")]
        public async Task <IActionResult> DeleteUser(string id)
        {
            ApplecationUser user =await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return BadRequest("Id Is Not Found");
            }
            IdentityResult resul = await userManager.DeleteAsync(user);
            if (resul.Succeeded)
            return Ok();
            return BadRequest(resul.Errors);
        }

    }
}
