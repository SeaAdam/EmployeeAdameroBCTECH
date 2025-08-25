using EmployeeAdameroBCTECH.Dto;
using EmployeeAdameroBCTECH.Models;

namespace EmployeeAdameroBCTECH.Mappers
{
    public static class EmployeesMappers
    {
        public static EmployeesDto ToEmployeesDto (this Employee employeeModel)
        {
            return new EmployeesDto
            {
                Name = employeeModel.Name,
                Age = employeeModel.Age,
                Email = employeeModel.Email,
                Address = employeeModel.Address,
            };
        }
        
        public static Employee ToCreateEmployeesDto (this CreateEmployeesDto createEmployeesDto)
        {
            return new Employee
            {
                Name = createEmployeesDto.Name,
                Age = createEmployeesDto.Age,
                Email = createEmployeesDto.Email,
                Address = createEmployeesDto.Address,
            };
        }
    }
}
