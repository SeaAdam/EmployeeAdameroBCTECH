using EmployeeAdameroBCTECH.Data;
using EmployeeAdameroBCTECH.Interface;
using EmployeeAdameroBCTECH.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdameroBCTECH.Repository
{
    public class EmployeesRepository : IEmployeesRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> CreateAsync(Employee employeeModel)
        {
            await _context.Employees.AddAsync(employeeModel);
            await _context.SaveChangesAsync();

            return employeeModel;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }
    }
}
