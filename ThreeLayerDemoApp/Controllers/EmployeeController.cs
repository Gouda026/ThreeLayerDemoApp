using BusinessLogicLayer;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ThreeLayerDemoApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }
        public async Task<IActionResult> Index()
        {
            var employees = await employeeService.GetEmployeesAsync(); //this makes sure the business logic gets processed before returning the view
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            await employeeService.AddEmployeeAsync(employee);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var thisEmployee = await employeeService.GetEmployeeByIdAsync(id);
            await employeeService.GetDetailsAsync(thisEmployee);
            return View(thisEmployee);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var thisEmployee = await employeeService.GetEmployeeByIdAsync(id);
            return View(thisEmployee);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee editedEmployee)
        {
            await employeeService.EditEmployee(editedEmployee);
            return RedirectToAction("Index");
        }
    }
}
