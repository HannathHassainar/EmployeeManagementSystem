using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        public Task<Employee> GetByIdAsync(int id);
        public Task<Employee> CreateEmployee(Employee employee);
        public Task UpdateEmployee(Employee employee);
        public Task DeleteEmployee(Employee employee);
        public Task<IEnumerable<Employee>> GetAllEmployee();

    }
}
