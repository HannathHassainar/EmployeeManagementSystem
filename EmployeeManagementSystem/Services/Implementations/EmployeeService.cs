using EmployeeManagementSystem.DTO;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories.Interfaces;
using EmployeeManagementSystem.Services.Interfaces;

namespace EmployeeManagementSystem.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;    
        }
        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
           var item=await _employeeRepository.GetByIdAsync(id);
            return item;            
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            try
            {
                await _employeeRepository.CreateEmployee(employee);

            }
            catch (Exception ex)
            {
                throw;
            }
            return employee;
        }

        public async Task<Employee> UpdateEmployee(int id,Employee employee)
        {
            var item = await _employeeRepository.GetByIdAsync(id);
            item.Name = employee.Name;
            item.PassportDetails = employee.PassportDetails;
            item.ShareDetails= employee.ShareDetails;
            item.Address=employee.Address;
         
            await _employeeRepository.UpdateEmployee(item); 
            return item;
        }

        public async Task DeleteEmployee(int id)
        {
            var item = await _employeeRepository.GetByIdAsync(id);
            await _employeeRepository.DeleteEmployee(item);
        }

        public Task<IEnumerable<Employee>> GetAllEmployee()
        {
           var list=_employeeRepository.GetAllEmployee();
            return list;
        }

       
      
    }
}
