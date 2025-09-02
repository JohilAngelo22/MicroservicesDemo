using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5001");
var app = builder.Build();

app.MapPost("/login", async (UserModel user) =>
{
    // Hardcoded user for demo
    if (user.Username == "johil" && user.Password == "pass123")
    {
        var token = JwtService.GenerateToken(user.Username, user.audience);
        return Results.Ok(new { token });
    }

    return Results.Unauthorized();
});

app.Run();
