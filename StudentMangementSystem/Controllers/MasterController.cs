using Microsoft.AspNetCore.Mvc;
using StudentMangementSystem.Data;

namespace StudentMangementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllCountries")]
        public IActionResult GetAllCountries()
        {
            try
            {
                var list = _context.CountryMasters.ToList();
                return Ok(list);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("getStateByCountryId")]
        public IActionResult GetStateByCountry(int CountryId)
        {
            try
            {
                var statelist = _context.StateMasters.Where(s => s.countryId == CountryId).ToList();
                return Ok(statelist);

            }
            catch(Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("getDistrictByStateId")]
        public IActionResult GetDistrictByStateId(int StateId)
        {
            try
            {
                var districtlist = _context.DistrictMasters.Where(s => s.stateId == StateId).ToList();
                return Ok(districtlist);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
