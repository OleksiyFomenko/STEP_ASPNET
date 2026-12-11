namespace ClientManagementAPI.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(
            string userId,
            string email,
            IEnumerable<string> roles);
    }
}