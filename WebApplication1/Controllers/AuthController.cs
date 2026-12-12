using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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
       
        [HttpPost("register")]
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
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var resultaat = await _signInManager.PasswordSignInAsync(
                dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: false);

            if (!resultaat.Succeeded)
            {
                return Unauthorized();
            }

            return Ok();
        }

        // De React-app vraagt na een refresh op wie er ingelogd is (de cookie blijft bestaan).
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            string[] rollen = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
            return Ok(new { email = User.Identity!.Name, roles = rollen });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }
    }
}
