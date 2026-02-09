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
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllEmployeeAndBankDeatils")]
        public IActionResult GetAllEmployeeAndBankDeatils()
        {
            try
            {
                var list = (from e in _context.Employees join
                              b in _context.BankDeatails
                              on e.employee_id equals b.employee_id
                              select new
                              {
                                  e.first_name,
                                  e.last_name,
                                  e.hire_date,
                                  b.BankName,
                                  b.AccountNumber,
                                  b.IFSCCode
                              }).ToList();

                return Ok(list);
            }
            catch (Exception ex) {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost("CreateEmployee")]
        public IActionResult CreateNewEmployee(EmpBankViewModel obj)
        {
            try
            {
                Employees emp = new Employees()
                {
                    first_name = obj.first_name,
                    last_name = obj.last_name,
                    hire_date = obj.hire_date
                };
                _context.Employees.Add(emp);
                _context.SaveChanges();

                BankDeatails bankDetails = new BankDeatails()
                {
                    employee_id = emp.employee_id,
                    AccountNumber = obj.AccountNumber,
                    BankName = obj.BankName,
                    IFSCCode = obj.IFSCCode,
                   
                };
                _context.BankDeatails.Add(bankDetails);
                _context.SaveChanges();

                return Ok("Employee and Bank Details created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }

        }
    }
}
