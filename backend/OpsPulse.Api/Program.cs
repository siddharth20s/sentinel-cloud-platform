using OpsPulse.Infrastructure;
using OpsPulse.Infrastructure.Persistence;
using OpsPulse.Api.Hubs;
using OpsPulse.Application.Features.Incidents.Commands.CreateIncident;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidentById;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidents;
using OpsPulse.Application.Features.Incidents.Commands.AcknowledgeIncident;
using OpsPulse.Application.Features.Incidents.Commands.StartInvestigation;
using OpsPulse.Application.Features.Incidents.Commands.ResolveIncident;
using OpsPulse.Application.Features.Incidents.Commands.ReopenIncident;
using OpsPulse.Application.Features.Incidents.Commands.AssignIncident;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidentActivities;
using OpsPulse.Application.Features.Incidents.Commands.IngestEvent;
using OpsPulse.Api.BackgroundServices;
using OpsPulse.Api.Notifications;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Abstractions.Notifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OpsPulse.Api.Authentication;
using OpsPulse.Application.Abstractions.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<CreateIncidentHandler>();
builder.Services.AddScoped<GetIncidentByIdHandler>();
builder.Services.AddScoped<GetIncidentsHandler>();
builder.Services.AddScoped<AcknowledgeIncidentHandler>();
builder.Services.AddScoped<StartInvestigationHandler>();
builder.Services.AddScoped<ResolveIncidentHandler>();
builder.Services.AddScoped<ReopenIncidentHandler>();
builder.Services.AddScoped<AssignIncidentHandler>();
builder.Services.AddScoped<GetIncidentActivitiesHandler>();
builder.Services.AddScoped<IngestEventHandler>();

builder.Services.AddSignalR();
builder.Services.AddSingleton<IIncidentNotifier, SignalRIncidentNotifier>();
builder.Services.AddHostedService<OutboxProcessor>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("OpsPulseFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT signing key is not configured.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT issuer is not configured.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT audience is not configured.");

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = System.Security.Claims.ClaimTypes.Name,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, DatabaseUserService>();

var app = builder.Build();

// Database initialization: migrate first, then seed demo accounts.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var dbContext = services.GetRequiredService<OpsPulseDbContext>();

    const int maxAttempts = 12;
    var initialized = false;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            logger.LogInformation(
                "Applying database migrations. Attempt {Attempt}/{MaxAttempts}",
                attempt,
                maxAttempts);

            await dbContext.Database.MigrateAsync();

            initialized = true;
            break;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            logger.LogWarning(
                ex,
                "Database initialization attempt {Attempt} failed. Retrying in 5 seconds.",
                attempt);

            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    if (!initialized)
    {
        await dbContext.Database.MigrateAsync();
    }

    var seeder = new DemoUserSeeder(
        services.GetRequiredService<IApplicationDbContext>(),
        services.GetRequiredService<IConfiguration>());

    await seeder.SeedAsync();

    logger.LogInformation("Database migrations and demo-user seeding completed.");
}

app.UseCors("OpsPulseFrontend");

app.MapHub<IncidentHub>("/hubs/incidents");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS is terminated at the reverse proxy in the deployed architecture.
// The local container stack communicates over its private Docker network.

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "Healthy"
}));

app.MapGet("/health/ready", async (OpsPulseDbContext dbContext) =>
{
    var connected = await dbContext.Database.CanConnectAsync();

    return connected
        ? Results.Ok(new { status = "Ready" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
});

app.Run();
