using ClientManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagementAPI.Controllers
{
    [Authorize(Roles ="Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RolesController(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // Створення ролі
        [HttpPost("create")]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                return BadRequest("Роль вже існує");
            }

            var result = await _roleManager.CreateAsync(
                new IdentityRole(roleName));

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Роль створено");
        }

        // Призначення ролі
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole(
            string userId,
            string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("Користувача не знайдено");
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                return BadRequest("Роль не існує");
            }

            var result = await _userManager.AddToRoleAsync(
                user,
                roleName);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Роль призначено");
        }

        // Видалення ролі у користувача
        [HttpPost("remove")]
        public async Task<IActionResult> RemoveRole(
            string userId,
            string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound("Користувача не знайдено");
            }

            var result = await _userManager.RemoveFromRoleAsync(
                user,
                roleName);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Роль видалено у користувача");
        }
    }
}


