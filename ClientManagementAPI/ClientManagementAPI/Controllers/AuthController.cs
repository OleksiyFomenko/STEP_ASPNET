using ClientManagementAPI.DTO;
using ClientManagementAPI.DTO.UserDTO;
using ClientManagementAPI.Models;
using ClientManagementAPI.Services;
using ClientManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            IJwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
          UserRegisterDto model)
        {
            // Перевіряємо, чи існує користувач
            var existingUser = await _userManager
                .FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    Message = "Користувач з таким email вже існує"
                });
            }

            // Створюємо нового користувача
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                RegistrationDate = DateTime.UtcNow
            };

            // Створюємо користувача через Identity
            var result = await _userManager
                .CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    Errors = result.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                Message = "Користувача успішно зареєстровано",
                UserId = user.Id
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            UserLoginDto dto)
        {
            var user = await _userManager
                .FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return Unauthorized(
                    new { message = "Невірний email або пароль" });
            }

            var passwordValid = await _userManager
                .CheckPasswordAsync(user, dto.Password);

            if (!passwordValid)
            {
                return Unauthorized(
                    new { message = "Невірний email або пароль" });
            }

            var roles = await _userManager
                .GetRolesAsync(user);

            var token = _jwtService.GenerateToken(
                user.Id,
                user.Email!,
                roles);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                Roles = roles,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            });
        }
    }
}
