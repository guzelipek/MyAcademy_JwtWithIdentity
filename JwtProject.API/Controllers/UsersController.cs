using JwtProject.API.DTOs.UserDtos;
using JwtProject.API.Entities;
using JwtProject.API.Options;
using JwtProject.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace JwtProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserManager<AppUser> _userManager, IJwtService _jwtService, IOptions<JwtOptions> jwtOptions) : ControllerBase
    {
        private readonly JwtOptions _jwtOptions = jwtOptions.Value;
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto model)
        {
            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName= model.FirstName,
                LastName= model.LastName
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                //return Created();
                return Ok("Kullanıcı Kaydı Başarılı Oldu");
            }

            return BadRequest(result.Errors);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto model)
        {
            var user = await _userManager.FindByNameAsync(model.UserNameOrEmail);
            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(model.UserNameOrEmail);
            }

            if (user == null)
            {
                return BadRequest("Kullanıcı Bulunamadı");
            }

            var result = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!result)
            {
                return BadRequest("Email/Kullanıcı Adı veya Şifre Hatalı");
            }

            var token = await _jwtService.GenerateTokenAsync(user);
            return Ok(new { Token = token,
                ExpireTime=DateTime.Now.AddMinutes(_jwtOptions.ExpireInMinutes) });
        }

       
    }
}
