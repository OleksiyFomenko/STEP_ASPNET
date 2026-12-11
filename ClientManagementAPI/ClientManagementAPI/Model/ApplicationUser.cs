using Microsoft.AspNetCore.Identity;

namespace ClientManagementAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime RegistrationDate { get; set; }

        public string? AvatarUrl { get; set; }
    }
}
