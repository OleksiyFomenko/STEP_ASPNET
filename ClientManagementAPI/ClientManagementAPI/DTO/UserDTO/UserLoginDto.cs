using System.ComponentModel.DataAnnotations;

namespace ClientManagementAPI.DTO.UserDTO
{
    public class UserLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

    }
}
