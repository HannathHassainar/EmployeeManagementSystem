using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeContext _employeeContext;
        public EmployeeRepository(EmployeeContext employeeContext)
        {
                _employeeContext=employeeContext;
        }
        public async Task<Employee> CreateEmployee(Employee employee)
        {
            try
            {
                var item = await _employeeContext.Employees.AddAsync(employee);
                await _employeeContext.SaveChangesAsync();
                return item.Entity;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteEmployee(Employee employee)
        {
            _employeeContext.Employees.Remove(employee);
            await _employeeContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employee>> GetAllEmployee()
        {
            var list = await _employeeContext.Employees.ToListAsync();
            return list;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var item = await _employeeContext.Employees.FindAsync(id);
            return item;
        }

        public async Task UpdateEmployee(Employee employee)
        {
            _employeeContext.Employees.Update(employee);
            await _employeeContext.SaveChangesAsync();
        }
    }
}
