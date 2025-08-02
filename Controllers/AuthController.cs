using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestAPI.DTO;
using TestAPI.Models;

namespace TestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplecationUser> userManager;
        public AuthController(UserManager<ApplecationUser> _userManger  )
        {
           userManager = _userManger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Resister([FromBody] RegisterDTO registerDTO)
        {
            ApplecationUser applecationUser = new ApplecationUser
            {
                UserName =registerDTO.FullName,
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                Country =registerDTO.Country
            };

           var resalt = await userManager.CreateAsync(applecationUser, registerDTO.Password);
            if(!resalt.Succeeded)
            {
                return BadRequest(resalt.Errors);
            }
            await userManager.AddToRoleAsync(applecationUser,"USER");
            return Ok("User Registered");
        }


    }
}
