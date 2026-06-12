using System.Security.Claims; // The System.Security.Claims namespace provides classes for working with claims-based identity, which is a common way to represent user information in modern authentication systems. In the CurrentUserService class, we use the ClaimTypes class from this namespace to access specific claim types such as NameIdentifier, Email, and Role when retrieving user information from the HTTP context.
using AppointmentScheduler.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AppointmentScheduler.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService // The CurrentUserService class implements the ICurrentUserService interface 
{
    private readonly IHttpContextAccessor _httpContextAccessor; // The IHttpContextAccessor interface is used to access the current HTTP context, which contains information about the current request and the authenticated user. By injecting this service, we can retrieve user claims and other relevant information about the currently authenticated user throughout the application without needing to pass user information explicitly through method parameters. in simpler terms, it allows us to access the current user's information from anywhere in the application, making it easier to implement features that depend on user identity and roles.

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) // The FindFirstValue method is used to retrieve the value of a specific claim type from the user's claims. In this case, we are looking for the NameIdentifier claim, which typically contains the user's unique identifier (UserId). If the claim is not found, we also check for a custom "sub" claim, which is commonly used in JWT tokens to represent the subject (user) of the token. We then attempt to parse the retrieved value as a GUID and return it as the UserId. If parsing fails or if no relevant claim is found, we return null.
                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");
            return Guid.TryParse(value, out var id) ? id : null; // Attempt to parse the retrieved claim value as a GUID. If parsing is successful, return the parsed GUID as the UserId; otherwise, return null. This ensures that we only return a valid GUID as the UserId and handle cases where the claim value might not be in the expected format.
        }
    }

    public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("email");

    public string? Role => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}

// The CurrentUserService class provides properties to access information about the currently authenticated user, such as their UserId, Email, Role, and authentication status. It uses the IHttpContextAccessor to access the current HTTP context and retrieve user claims, allowing other parts of the application to easily access user information without needing to directly interact with the HTTP context or claims.

// Claims are pieces of information about the user stored in the token. They can include the user's unique identifier (UserId), email address, role, and other relevant data. By using claims, we can easily access user information throughout the application without needing to query the database or pass user information explicitly through method parameters. This makes it easier to implement features that depend on user identity and roles, such as authorization checks and personalized content.
//ClaimTypes is a built-in .NET class that provides standard claim name constants. For example, ClaimTypes.NameIdentifier is a constant that represents the claim type for the user's unique identifier (UserId), ClaimTypes.Email represents the claim type for the user's email address, and ClaimTypes.Role represents the claim type for the user's role. By using these constants, we can ensure that we are accessing the correct claims when retrieving user information from the HTTP context.

/* What is IHttpContextAccessor?
* In ASP.NET Core, HttpContext contains information about the current HTTP request. But you can't access it directly in classes outside controllers.
* IHttpContextAccessor is a "bridge" that lets you access HttpContext from ANY class.
*/ 

// Program.cs
// builder.Services.AddHttpContextAccessor();  // This makes IHttpContextAccessor available for injection throughout the application, allowing us to access the current HTTP context and user information from any service or component that needs it, such as the CurrentUserService.