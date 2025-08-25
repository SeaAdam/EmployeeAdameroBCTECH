using EmployeeAdameroBCTECH.Data;
using EmployeeAdameroBCTECH.Dto;
using EmployeeAdameroBCTECH.Interface;
using EmployeeAdameroBCTECH.Mappers;
using EmployeeAdameroBCTECH.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdameroBCTECH.Controllers
{
    [ApiController]
    [Route("/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeesRepository _employeesRepo;
        public EmployeesController(ApplicationDbContext context, IEmployeesRepository employeesRepo)
        {
            _context = context;
            _employeesRepo = employeesRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployees([FromBody] CreateEmployeesDto createEmployeesDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var employeeModel = createEmployeesDto.ToCreateEmployeesDto();
            await _employeesRepo.CreateAsync(employeeModel);

            return StatusCode(201, employeeModel.ToEmployeesDto());
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employeeModel = await _employeesRepo.GetAllAsync();

            var employeeDto = employeeModel.Select(e => e.ToEmployeesDto());

            if (employeeDto == null)
            {
                return NotFound();
            }

            return Ok(employeeDto);

        }


    }
}
