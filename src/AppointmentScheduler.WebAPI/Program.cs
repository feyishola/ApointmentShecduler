using AppointmentScheduler.Application;
using AppointmentScheduler.Infrastructure;
using AppointmentScheduler.Infrastructure.BackgroundJobs;
using AppointmentScheduler.Infrastructure.Persistence;
using AppointmentScheduler.WebAPI.Middleware;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Appointment Scheduler API",
        Version = "v1",
        Description = "REST API for the Appointment Scheduling System"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Appointment Scheduler API v1"));
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthentication(); // This line adds the authentication middleware to the request pipeline, which is responsible for validating incoming requests based on the configured authentication scheme (in this case, JWT Bearer tokens). By including this middleware, we ensure that any API endpoints that require authentication will properly validate the JWT tokens provided in the Authorization header of incoming requests, allowing us to secure our API and manage user access effectively.
app.UseAuthorization(); // This line adds the authorization middleware to the request pipeline, which is responsible for enforcing authorization policies and checking user permissions for accessing specific API endpoints. By including this middleware after the authentication middleware, we ensure that once a user is authenticated, their permissions and roles will be evaluated against the defined authorization policies to determine if they are allowed to access the requested resource. This helps us implement role-based access control and secure our API endpoints based on user roles and permissions.

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireAllowAllFilter()]
});

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await SeedData.SeedAsync(context, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

RecurringJob.AddOrUpdate<AppointmentReminderJob>(
    "appointment-reminders",
    job => job.ProcessUpcomingRemindersAsync(),
    "0 * * * *");

app.Run();

public class HangfireAllowAllFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}
