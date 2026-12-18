using ClientManagementAPI.Configuration;
using ClientManagementAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClientManagementAPI.Services
{
    public class JwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }

        public void GenerateToken()
        {
            string issuer = _jwtSettings.Issuer;
            string audience = _jwtSettings.Audience;

            int expiration = _jwtSettings.ExpirationMinutes;
        }
    }
}
