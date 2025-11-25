using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdminPortal.Controllers
{
    //localhost:xxxx/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private ApplicationDbContext _dbContext;

        public EmployeesController(ApplicationDbContext dbContext)//injecting the Databsee and we have created a ApplicationDbContext to communicate with the databse that class we are
            //taken here and giving a variable to it and that variable is assigned to a private field of our Controller variable so that eveything in database will display in this.
        {
            this._dbContext = dbContext;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
        var allEmployees= _dbContext.Employees.ToList();
        //taken a variable to store = ourprivate variable which has all database to display.from Employees table which given in Database .ToList() to represent list of items present
        return Ok(allEmployees);//returning Ok Status (writing stored variable)
            //or
            //return Ok(_dbContext.Employees.ToList());
        }
        [HttpGet]
        [Route("id:guid")]
        public IActionResult GetEmployeesById(Guid id)
        {
         var emp=_dbContext.Employees.Find(id);
            if (emp is null)
            {
                return NotFound();
            }
            return Ok(emp);
        }
        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)//we are asking user to give this details
        {
            var employeeEntity = new Employee()//Converting the Entity into DTo
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,
            };//By adding Dto we will see the separation of concern
            _dbContext.Employees.Add(employeeEntity);
            _dbContext.SaveChanges();
            return Ok(employeeEntity);
        }
        [HttpPut]
        [Route("id:guid")]
        public IActionResult UpdateEmployee(Guid id,UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = _dbContext.Employees.Find(id);
            if (employee is null)
            {
                return NotFound();
            }
            employee.Name= updateEmployeeDto.Name;
            employee.Email= updateEmployeeDto.Email;
            employee.Phone= updateEmployeeDto.Phone;
            employee.Salary= updateEmployeeDto.Salary;
            _dbContext.SaveChanges();
            return Ok(employee);
        }
        [HttpDelete]
        [Route("id:guid")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var emp = _dbContext.Employees.Find(id);
            if (emp is null)
            {
                return NotFound();
            }
            _dbContext.Employees.Remove(emp);
            _dbContext.SaveChanges();
            return Ok(emp);
        }
    }
}
