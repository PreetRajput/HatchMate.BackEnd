using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NSwag.AspNetCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using WebApplication1.services;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

Console.WriteLine("Starting application...");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "My API";
    config.Version = "v1";
    // config.UseXmlDocumentation = true;  // Enable XML comments
});
builder.Services.AddAutoMapper(typeof(Program));
// Validate JWT key length early so the runtime error becomes actionable.
var jwtKeyString = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKeyString))
{
    throw new InvalidOperationException("Configuration value 'Jwt:Key' is missing. Add a secure key of at least 32 bytes (256 bits).");
}
var jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKeyString);
if (jwtKeyBytes.Length < 32)
{
    throw new InvalidOperationException($"Configuration value 'Jwt:Key' must be at least 32 bytes (256 bits). Current length: {jwtKeyBytes.Length} bytes.");
}
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });
builder.Services.AddSingleton<JWTservice>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddAuthorization();


var app = builder.Build();

app.UseOpenApi();
app.UseSwaggerUI();
app.Urls.Add("http://0.0.0.0:5000"); // 0.0.0.0 = all interfaces
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
