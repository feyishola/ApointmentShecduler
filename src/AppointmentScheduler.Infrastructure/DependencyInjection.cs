using System.Text;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Interfaces;
using AppointmentScheduler.Infrastructure.Services;
using AppointmentScheduler.Infrastructure.BackgroundJobs;
using AppointmentScheduler.Infrastructure.Identity;
using AppointmentScheduler.Infrastructure.Persistence;
// using AppointmentScheduler.Infrastructure.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace AppointmentScheduler.Infrastructure;

public static class DependencyInjection
{
    // This method is responsible for registering all the services and dependencies that the infrastructure layer provides. It sets up the database context, repositories, caching, authentication, and background job processing. By centralizing this configuration in one place, we can easily manage and maintain our dependencies as the application grows.
    // the 'this' keyword allows us to call this method(AddInfrastructure) directly on an IServiceCollection instance, making it easy to integrate into the application's startup configuration. For example, in the Program.cs or Startup.cs file, we can simply call services.AddInfrastructure(configuration) to register all these services at once.
    //The this keyword in that position makes this an extension method. It's a special C# feature that allows you to "add" new methods to existing types without modifying them. in this case, we're adding the AddInfrastructure method to the IServiceCollection interface, which is a core part of ASP.NET Core's dependency injection system. This allows us to call AddInfrastructure directly on any IServiceCollection instance, making our startup configuration cleaner and more modular.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        var redisConnection = configuration["Redis:ConnectionString"]
            ?? throw new InvalidOperationException("Redis connection string is not configured.");
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnection));
        services.AddScoped<ICacheService, CacheService>();

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IDateTimeService, DateTimeService>();
        services.AddScoped<IEmailService, MockEmailService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddHttpContextAccessor(); // This line registers the IHttpContextAccessor service, which allows us to access the current HTTP context and user information from any service or component that needs it, such as the CurrentUserService. By adding this service, we can retrieve user claims and other relevant information about the currently authenticated user throughout the application without needing to pass user information explicitly through method parameters.
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.Configure<JwtSettings>(configuration.GetSection(nameof(JwtSettings))); // This line binds the JwtSettings class to the corresponding section in the configuration file (e.g., appsettings.json). By doing this, we can easily access JWT-related settings such as the secret key, issuer, audience, and token expiry time throughout the application by injecting IOptions<JwtSettings> into our services. This promotes a clean separation of configuration and code, making it easier to manage and maintain our application's settings.

        var jwtSettings = configuration.GetSection(nameof(JwtSettings)).Get<JwtSettings>() // This line retrieves the JwtSettings instance from the configuration. It uses the GetSection method to access the relevant section in the configuration file and then calls Get<JwtSettings>() to bind it to an instance of the JwtSettings class. If the settings are not properly configured, it throws an InvalidOperationException, ensuring that we have the necessary JWT settings available for authentication configuration later in the method.
            ?? throw new InvalidOperationException("JwtSettings are not configured.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // This line adds authentication services to the application and specifies that we will be using JWT Bearer tokens for authentication. It sets up the necessary infrastructure for handling authentication in the application, allowing us to secure our API endpoints and manage user access based on JWT tokens.
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

// The code below configures Hangfire, a popular library for background job processing in .NET applications. It sets up Hangfire to use PostgreSQL as the storage backend, allowing it to persist job data in a PostgreSQL database. The configuration includes setting the data compatibility level, using a simple assembly name type serializer, and applying recommended serializer settings. The connection string for the PostgreSQL database is retrieved from the application's configuration, either from "HangfireConnection" or "DefaultConnection". After configuring Hangfire, it adds a Hangfire server to process background jobs and registers the AppointmentReminderJob class as a scoped service, enabling it to be used for scheduling and executing appointment reminder jobs in the background.
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(opts =>
                opts.UseNpgsqlConnection(
                    configuration.GetConnectionString("HangfireConnection")
                    ?? configuration.GetConnectionString("DefaultConnection"))));

        services.AddHangfireServer(); // This line adds a Hangfire server to the application's service collection, enabling it to process background jobs. The Hangfire server runs in the background and listens for incoming jobs that need to be executed. By adding this server, we can schedule and execute background tasks, such as sending appointment reminders, without blocking the main application thread or affecting the user experience.
        services.AddScoped<AppointmentReminderJob>(); // This line registers the AppointmentReminderJob class as a scoped service in the dependency injection container. By doing this, we can inject the AppointmentReminderJob into other services or controllers that need to schedule or execute appointment reminder jobs. The scoped lifetime ensures that a new instance of the AppointmentReminderJob is created for each HTTP request, allowing it to maintain state and dependencies specific to that request while still being reusable across different requests.

        return services;
    }
}



/**
*           Summary: The this Keyword in Extension Methods

Question	                                    Answer
What does this do?	                Marks the first parameter as the type being extended
What is the method called?	         An extension method
How do you call it?	                object.Method() instead of Class.Method(object)
Where must it live?	                In a static class
Why use it for DI?	                 Keeps Program.cs clean, organizes registrations by layer
Do you need a using statement?	    Yes - must import the namespace containing the static class
Can you chain them?	                Yes - if they return the same type
*/