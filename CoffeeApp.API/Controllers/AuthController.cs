using CoffeeApp.API.DTOs.UserDtos;
using CoffeeApp.API.Entities;
using CoffeeApp.API.Options;
using CoffeeApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace CoffeeApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController(UserManager<AppUser> _userManager,
                                IJwtService _jwtService,
                                IOptions<JwtOptions> jwtOptions) : ControllerBase
    {
        private readonly JwtOptions _jwtOptions = jwtOptions.Value;


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {

            var user = await _userManager.FindByNameAsync(dto.Username);

            if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");
            }

            //token işlemleri

            var token = await _jwtService.GenerateTokenAsync(user);
            return Ok(new LoginResponseDto
            {
                Token = token
                ,
                ExpireTime = DateTime.Now.AddMinutes(_jwtOptions.ExpiredInMinutes)
            });  //json object dönüyor
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue("id");
            var user = userId is null ? null : await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Unauthorized();

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }
    }

}
