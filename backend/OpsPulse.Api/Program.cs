using OpsPulse.Infrastructure;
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
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OpsPulse.Api.Authentication;
using OpsPulse.Application.Abstractions.Authentication;
using OpsPulse.Api.Contracts.Auth;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
using (var scope = app.Services.CreateScope())
{
    var seeder = new DemoUserSeeder(
        scope.ServiceProvider.GetRequiredService<IApplicationDbContext>());

    await seeder.SeedAsync();
}
app.UseCors("OpsPulseFrontend");

app.MapHub<IncidentHub>("/hubs/incidents");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
