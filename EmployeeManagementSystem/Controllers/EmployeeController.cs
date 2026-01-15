using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;  
        }
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            var list = await _employeeService.GetAllEmployee();
            return View(list);
        }

        // GET: EmployeeController/Details/5
        public async Task<ActionResult> Details(int id)
        {
          var item=  await _employeeService.GetEmployeeByIdAsync(id);
            return View(item);
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
           
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Employee emp)
        {
            try
            {
               await _employeeService.CreateEmployee(emp);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var Item = await _employeeService.GetEmployeeByIdAsync(id);
            return View(Item);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id,Employee employee)
        {
            try
            {
                await _employeeService.UpdateEmployee(id, employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Delete/5
        public async  Task<ActionResult> Delete(int id)
        {
          var item=  await _employeeService.GetEmployeeByIdAsync(id);
            return View(item);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id,Employee employee)
        {
            try
            {
                await _employeeService.DeleteEmployee(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
