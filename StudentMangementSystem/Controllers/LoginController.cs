using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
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

                return Ok(new
                {
                    message = "Login successful",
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
