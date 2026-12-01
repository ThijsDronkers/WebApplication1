using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthController(UserManager<IdentityUser> userManager,
                                 SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
       
        [HttpPost("aanmelden")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            IdentityUser gebruiker = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            IdentityResult resultaat = await _userManager.CreateAsync(gebruiker, dto.Password);

            if (!resultaat.Succeeded)
            {
                return BadRequest(resultaat.Errors);
            }

            await _userManager.AddToRoleAsync(gebruiker, "Gast");
            return Ok();
        }
        
        [HttpPost("inloggen")]
        public async Task<IActionResult> Inloggen(LoginDto dto)
        {
            var resultaat = await _signInManager.PasswordSignInAsync(
                dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: false);

            if (!resultaat.Succeeded)
            {
                return Unauthorized();
            }

            return Ok();
        }
    }
}
