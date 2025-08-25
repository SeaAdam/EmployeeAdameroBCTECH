using EmployeeAdameroBCTECH.Models;

namespace EmployeeAdameroBCTECH.Interface
{
    public interface IEmployeesRepository
    {
        Task<Employee> CreateAsync (Employee employeeModel);
        Task<List<Employee>> GetAllAsync ();
    }
}
