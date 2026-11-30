using JwtProject.API.DTOs.RoleDtos;
using JwtProject.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JwtProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController(RoleManager<AppRole> _roleManager,
        UserManager<AppUser> _userManager) : ControllerBase
    {
        [HttpPost("createRole")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
        {
            var result = await _roleManager.CreateAsync(new AppRole { Name = dto.Name });
            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Rol başarıyla oluşturuldu.");
        }

        [HttpPost("assignRole")]
        public async Task<IActionResult> AssignRole(AssignRoleDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user == null)
            {
                return BadRequest("Kullanıcı Bulunamadı");
            }

            var role = await _roleManager.FindByNameAsync(dto.RoleName);
            if (role == null)
            {
                return BadRequest("Rol Bulunamadı");
            }

            var result = await _userManager.AddToRoleAsync(user, role.Name);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Kullanıcıya rol başarıyla atandı.");
        }

    }
}
