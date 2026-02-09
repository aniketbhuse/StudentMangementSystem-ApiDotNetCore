using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentMangementSystem.Data;
using StudentMangementSystem.Models;

namespace StudentMangementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CityController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CityController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllCity")]
        public IActionResult Get()
        {
            try
            {
                var city = _context.CityMasters.ToList();
                return Ok(city);
            }
            catch (Exception ex)
            {

                return BadRequest(new
                {
                    Message = "An error occurred while fetching city data.",
                    Error = ex.Message
                });
            }
        }

        [HttpPost("CreateNewCity")]
        public IActionResult Add(CityMaster city)
        {
            try
            {
                var cityExist = _context.CityMasters.FirstOrDefault(c => c.CityName == city.CityName);
                if (cityExist == null) 
                { 
                    _context.CityMasters.Add(city);
                    _context.SaveChanges();
                    return Created("City Created",cityExist);
                }
                else
                {
                    return BadRequest("City Alrady Exist");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = "City Already Exist",
                    Error = ex.Message
                });

            }
        }
    }
}
