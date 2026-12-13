using System.Text.Json;
using System.Text.Json.Serialization;
using ArpaBackendChallenge.Api.Infrastructure;
using ArpaBackendChallenge.Application;
using ArpaBackendChallenge.Infrastructure;
using ArpaBackendChallenge.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Register Application (MediatR, FluentValidation) and Infrastructure (EF Core, PostgreSQL) layers.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        // Reject unknown or read-only fields sent in incoming JSON request bodies (HTTP 400).
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    });

// Register global exception handling returning standardized ProblemDetails responses.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Configure JWT Bearer authentication using Keycloak as the OpenID Connect authority.
var jwtAuthority = builder.Configuration["Authentication:Authority"];
var jwtAudience = builder.Configuration["Authentication:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = jwtAuthority;
        options.Audience = jwtAudience;
        options.RequireHttpsMetadata = builder.Configuration.GetValue("Authentication:RequireHttpsMetadata", false);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = !string.IsNullOrWhiteSpace(jwtAuthority),
            // Accept tokens issued from both host (localhost:8080) and internal Docker network (keycloak:8080).
            ValidIssuers = [
                "http://localhost:8080/realms/arpa-realm",
                "http://keycloak:8080/realms/arpa-realm"
            ],
            ValidateAudience = false,
            ValidateLifetime = true,
        };
    });

builder.Services.AddAuthorization();
// Configure OpenAPI document generation with JWT Bearer security scheme support.
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

// Automatically apply pending EF Core migrations on startup when running against a relational database.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

app.UseExceptionHandler();

// Expose OpenAPI specification and Scalar interactive API reference UI.
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "Arpa Backend Challenge API";
    options.AddPreferredSecuritySchemes("Bearer");
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Expose Program class to WebApplicationFactory<Program> for integration testing.
public partial class Program;