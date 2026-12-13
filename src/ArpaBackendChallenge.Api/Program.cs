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

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        // Garante additionalProperties: false e rejeita campos readOnly enviados no payload
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

//Configuração JWT Bearer (keycloak / oauth 2.0)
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
            ValidIssuers = [
                "http://localhost:8080/realms/arpa-realm",
                "http://keycloak:8080/realms/arpa-realm"
            ],
            ValidateAudience = false,
            ValidateLifetime = true,
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

app.UseExceptionHandler();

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

// Necessário para os testes de integração com WebApplicationFactory<Program>
public partial class Program;