using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public class EmployeeRepository : IEmployeeRepository //implementing the interace, meaning we have to implement all of the methods that exist in it
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext applicationDbContext)
        {
            this._context = applicationDbContext;
        }

        //Implement GetEmployeesAsync method from our IEmployeeRepository interface
        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
           await _context.Employees.AddAsync(employee);
           await _context.SaveChangesAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task GetDetailsAsync(Employee employeeWithDetails)
        {
            var employee = await _context.Employees.FindAsync(employeeWithDetails.Id);
        }

        public async Task EditEmployee(Employee editedEmployee)
        {
            var employee = await _context.Employees.FindAsync(editedEmployee.Id);
            employee.FirstName = editedEmployee.FirstName;
            employee.LastName = editedEmployee.LastName;
            employee.Position = editedEmployee.Position;
            employee.Salary = editedEmployee.Salary;
            await _context.SaveChangesAsync();

        }
    }
}
