using DigitalBank.Application.Interfaces;
using DigitalBank.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DigitalBank.Infrastructure.Auth
{
    public class JwtTokenProvider : ITokenProvider
    {
        private readonly JwtSettings _settings;

        public JwtTokenProvider(JwtSettings settings) => _settings = settings;

        public string CreateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new("name", $"{user.FirstName} {user.LastName}"),
                new("role", user.Role.ToString()),
                new("firstName", user.FirstName),
                new("lastName", user.LastName),
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
