using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StudentMangementSystem.Data;
using StudentMangementSystem.Models;
using StudentMangementSystem.ViewModels;

namespace StudentMangementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public LoginController(ApplicationDbContext context, IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _jwtSettings = jwtOptions.Value;
        }

        [HttpPost("BatchLogin")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest("Username and password are required.");
                }

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.UserName == request.UserName && s.Password == request.Password);

                if (student == null)
                {
                    return Unauthorized("Invalid username or password.");
                }

                if (!student.IsActive)
                {
                    return Unauthorized("This account is not active. Contact support.");
                }

                // create claims
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, student.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("studentId", student.Id.ToString()),
                    new Claim("fullName", $"{student.FName} {student.LName}")
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var expires = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationMinutes > 0 ? _jwtSettings.DurationMinutes : 60);

                var token = new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: expires,
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new
                {
                    message = "Login successful",
                    token = tokenString,
                    expires = expires,
                    studentId = student.Id,
                    userName = student.UserName,
                    fullName = $"{student.FName} {student.LName}",
                    email = student.Email
                });
            }
            catch (Exception ex)
            {
                // log ex if needed
                return StatusCode(500, "An internal error occurred while processing the login.");
            }
        }

    }
}
