using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AppointmentScheduler.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _settings; // appsettings.json file contains a section named "JwtSettings"

    public TokenService(IOptions<JwtSettings> settings) // The IOptions<JwtSettings> interface is used to access the JWT settings that are configured in the application's configuration file (e.g., appsettings.json). By injecting IOptions<JwtSettings> into the constructor, we can retrieve the JWT-related settings such as the secret key, issuer, audience, and token expiry time. This allows us to generate JWT tokens based on the configured settings, ensuring that our authentication mechanism is flexible and can be easily managed through configuration without hardcoding values in the code.
    {
        _settings = settings.Value; // The Value property of IOptions<T> is used to access the actual instance of the JwtSettings class that contains the JWT configuration values. By assigning settings.Value to the _settings field, we can easily access the JWT settings throughout the TokenService class when generating tokens, ensuring that we are using the correct configuration values for token generation and validation.
    }

    public string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// The TokenService class is responsible for generating JWT tokens for authenticated users. It uses the JwtSettings configuration to create a symmetric security key and signing credentials, and it defines a set of claims that will be included in the token (such as the user's ID, email, role, first name, last name, and a unique identifier for the token). The GenerateToken method creates a JwtSecurityToken with the specified issuer, audience, claims, expiration time, and signing credentials, and then returns the serialized token string that can be used for authentication in API requests.