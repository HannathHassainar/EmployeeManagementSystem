using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        public Task<Employee> GetEmployeeByIdAsync(int id);
        public Task<Employee> CreateEmployee(Employee employee);
        public Task<Employee> UpdateEmployee(int id,Employee employee);
        public Task DeleteEmployee(int id);
        public Task<IEnumerable<Employee>> GetAllEmployee();
    }
}
