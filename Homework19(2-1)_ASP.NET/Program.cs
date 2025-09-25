using Homework19_2_1__ASP.NET.Data;
using Homework19_2_1__ASP.NET.Mapping;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Homework19_2_1__ASP.NET.Services;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductReviewsDb"));

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "supersecretkey";
var jwtExpiry = int.Parse(builder.Configuration["Jwt:ExpiryMinutes"] ?? "60");

builder.Services.AddSingleton(new Homework19_2_1__ASP.NET.Services.JwtService(jwtSecret, jwtExpiry));

builder.Services.AddSingleton(new JwtService(jwtSecret, jwtExpiry));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();