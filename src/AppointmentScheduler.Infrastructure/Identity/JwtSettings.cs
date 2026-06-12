namespace AppointmentScheduler.Infrastructure.Identity;

public class JwtSettings
{
    public string Secret { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
}

// The JwtSettings class is a simple POCO (Plain Old CLR Object) that represents the configuration settings for JWT authentication. It includes properties for the secret key used to sign the tokens, the token expiry time in minutes, the issuer of the token, and the intended audience. This class is typically populated from the application's configuration (e.g., appsettings.json) and is used throughout the authentication process to generate and validate JWT tokens. By centralizing these settings in a single class, we can easily manage and maintain our JWT configuration as our application evolves.