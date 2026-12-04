using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var b = WebApplication.CreateBuilder(args);
var key = b.Configuration["Jwt:Key"]
    ?? throw new Exception("Isi Jwt:Key");
if (Encoding.UTF8.GetByteCount(key) < 32)
    throw new Exception("Key minimal 32 byte");
b.Services.AddControllers();
b.Services.AddSingleton<DemoUser>();
b.Services.AddCors(o => o.AddPolicy("Angular", p =>
    p.WithOrigins("http://localhost:4200")
     .AllowAnyHeader().AllowAnyMethod()));
b.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new() {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "JwtLab",
            ValidAudience = "AngularLab",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.Zero
        };
    });
b.Services.AddAuthorization();
var app = b.Build();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
