using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMangementSystem.Data;
using StudentMangementSystem.Models;

namespace StudentMangementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            try
            {
                if (student == null)
                {
                    return BadRequest("Enter all Values");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return Ok(student);
            }

            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while saving the student record.");
            }
            
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);

                if (student == null)
                {
                    return NotFound($"Student with Id {id} not found.");
                }
                    

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while deleting the student.");
            }
            
        }
    }
}
